# Fluxo de Planejamento Financeiro: Metas e Categorias

O planejamento financeiro e a classificação de despesas no **Nievo EasyFin** são gerenciados pelo Monólito `NievoEasyFin.Core` através do controlador RESTful `UserController` operando sobre o esquema **`goals`** do PostgreSQL.

---

## 🎯 1. Gestão de Metas Financeiras (`goals.goals`)

As metas financeiras permitem que o usuário defina objetivos de economia (ex: Reserva de Emergência, Viagem, Compra de Imóvel) ou tetos orçamentários com prazos definidos.

```mermaid
flowchart TD
    User["Usuário no Frontend"] --> InputGoal["Preenche Nome, Descrição, Valor, % e Data de Expiração"]
    InputGoal --> PostGoal["POST /api/public/v1/User/goal (Bearer JWT)"]
    
    PostGoal --> ValToken{"Token JWT Válido?"}
    ValToken -->|Não| HTTP401["HTTP 401 Unauthorized"]
    ValToken -->|Sim| ExtractEmail["Extrai claim de e-mail e busca user_details.user"]
    
    ExtractEmail --> UserFound{"Usuário existe e está ativo?"}
    UserFound -->|Não| HTTP404["HTTP 404 Not Found (Usuário não encontrado)"]
    
    UserFound -->|Sim| ValRules{"Validações de Domínio<br/>- Nome: 2-99 chars<br/>- Amount > 0<br/>- ExpireAt > hoje"}
    ValRules -->|Falha| HTTP400Val["HTTP 400 Bad Request (Parâmetros inválidos)"]
    
    ValRules -->|Sucesso| CheckGoalName{"Meta ativa com mesmo nome já existe?"}
    CheckGoalName -->|Sim| HTTP400Exists["HTTP 400 Bad Request (Meta já cadastrada)"]
    
    CheckGoalName -->|Não| SaveGoal["Persiste em goals.goals (GoalModel.CreateGoal)"]
    SaveGoal --> HTTP200["HTTP 200 OK (Meta criada com sucesso)"]
```

### 📋 Consulta de Metas
- Endpoint: `GET /api/public/v1/User/goal`
- Suporta filtros por metas ativas/inativas (`active=true|false`) e paginação (`page`, `page_size`).
- Utiliza consulta Dapper otimizada com a *window function* `count(*) over() as Records` para obter o total de registros e os itens paginados em uma única viagem ao banco de réplica (`CoreReplica`).

### 1.1 Fluxo de Decisão — Atualização Parcial de Meta (`PATCH /api/public/v1/User/goal`)

Permite editar seletivamente um ou mais campos de uma meta ativa (`name`, `description`, `amount`, `expire_at`, `is_percent`) sem alterar seu estado `active = true`, aplicando teto percentual (`<= 100`) sobre a combinação efetiva de `is_percent` e `amount` e preservando unicidade de nome por usuário.

```mermaid
flowchart TD
    start_pg(["Início: Usuário solicita atualização parcial de meta"]) --> input_pg[/Recebe PATCH /api/public/v1/User/goal com Token JWT, id e campos opcionais/]
    input_pg --> val_pg{"Payload válido no PatchUserGoalValidatorAsync? (id > 0, ao menos 1 campo, limites de texto/valor/data futura)"}
    val_pg -->|"Não"| err_400_val_pg(["Fim: HTTP 400 Bad Request - Códigos 224..231, 233"])
    val_pg -->|"Sim"| check_user_pg{"Usuário existe em user_details.user?"}

    check_user_pg -->|"Não"| err_404_user_pg(["Fim: HTTP 404 Not Found - 234 USER_NOT_FOUND"])
    check_user_pg -->|"Sim"| check_goal_pg{"Meta ativa encontrada para id e user_id em goals.goals?"}

    check_goal_pg -->|"Não"| err_404_goal_pg(["Fim: HTTP 404 Not Found - 235 GOAL_NOT_FOUND"])
    check_goal_pg -->|"Sim"| calc_eff_pg["Calcula effectiveIsPercent e effectiveAmount (request ?? existingGoal)"]

    calc_eff_pg --> check_pct_pg{"effectiveIsPercent == true e effectiveAmount > 100?"}
    check_pct_pg -->|"Sim"| err_400_pct_pg(["Fim: HTTP 400 Bad Request - 232 INVALID_PERCENT_AMOUNT"])
    check_pct_pg -->|"Não"| check_name_chg{"Campo name foi informado e difere do nome atual?"}

    check_name_chg -->|"Sim"| check_dup_pg{"Existe outra meta ativa do usuário com o mesmo nome?"}
    check_dup_pg -->|"Sim"| err_400_dup_pg(["Fim: HTTP 400 Bad Request - 236 GOAL_ALREADY_EXIST"])
    check_dup_pg -->|"Não"| exec_upd_pg[(Executa GoalModel.UpdateGoalAsync preservando active = true e atualizando updated_at)]
    check_name_chg -->|"Não"| exec_upd_pg

    exec_upd_pg --> check_rows_pg{"rowsAffected > 0?"}
    check_rows_pg -->|"Não"| err_400_upd_pg(["Fim: HTTP 400 Bad Request - 237 NOT_UPDATED"])
    check_rows_pg -->|"Sim"| end_ok_pg(["Fim: HTTP 200 OK - PatchUserGoalResponse code 238"])
```

### 1.2 Fluxo de Decisão — Remoção Lógica de Meta em Cascata (`DELETE /api/public/v1/User/goal`)

Inativa a meta ativa do usuário (`goals.goals.active = false`) e propaga em lote (sem consultas N+1) a inativação de todas as categorias vinculadas (`goal_id`) e de toda a subárvore recursiva de subcategorias filhas (`parent_category`) utilizando travessia BFS segura contra ciclos (`CollectCategorySubtreeIds`), preservando intactas todas as transações existentes em `payment.transaction`.

```mermaid
flowchart TD
    start_del_goal(["Início: Usuário solicita remoção de meta financeira"]) --> input_del_goal[/"Recebe DELETE /api/public/v1/User/goal?id=... com Token JWT"/]
    input_del_goal --> val_del_goal{"Parâmetros válidos no DeleteUserGoalValidatorAsync? (email válido e id > 0)"}
    val_del_goal -->|"Não"| err_400_del_goal(["Fim: HTTP 400 Bad Request - Códigos 301..303"])
    val_del_goal -->|"Sim"| check_user_dg{"Usuário existe em user_details.user?"}

    check_user_dg -->|"Não"| err_404_user_dg(["Fim: HTTP 404 Not Found - 304 USER_NOT_FOUND"])
    check_user_dg -->|"Sim"| check_goal_dg{"Meta ativa encontrada para id e user_id em goals.goals?"}

    check_goal_dg -->|"Não"| err_404_goal_dg(["Fim: HTTP 404 Not Found - 305 GOAL_NOT_FOUND"])
    check_goal_dg -->|"Sim"| inact_goal[("Executa GoalModel.InactivateGoalAsync em CoreOrigin (active = false, updated_at)")]

    inact_goal --> check_rows_dg{"rowsAffected > 0?"}
    check_rows_dg -->|"Não"| err_400_dg(["Fim: HTTP 400 Bad Request - 306 NOT_DELETED"])
    check_rows_dg -->|"Sim"| load_cat_nodes[("Carrega nós ativos do usuário em consulta única (GetActiveCategoryHierarchyNodesByUserIdAsync)")]

    load_cat_nodes --> check_root_cats{"Existem categorias ativas vinculadas a goal_id == existingGoal.Id?"}
    check_root_cats -->|"Sim"| bfs_goal["CollectCategorySubtreeIds coleta raízes e todas as subcategorias descendentes (BFS sem N+1)"]
    bfs_goal --> inact_cats_goal[("Inativa categorias em lote via CategoryModel.InactivateCategoriesByIdsAsync (active = false)")]
    inact_cats_goal --> keep_tx_goal["Mantém transações em payment.transaction intactas"]
    check_root_cats -->|"Não"| keep_tx_goal

    keep_tx_goal --> end_ok_del_goal(["Fim: HTTP 200 OK - DeleteUserGoalResponse code 307"])
```

---

## 🏷️ 2. Hierarquia e Associação de Categorias (`goals.category`)

As categorias financeiras organizam os lançamentos do usuário e podem ser associadas a uma meta ou estruturadas hierarquicamente (subcategorias).

### ⚖️ Regra de Negócio Crucial: Exclusividade Mútua
Uma categoria **só pode ser criada com exatamente um vínculo**:
1. **Vinculada a uma Meta (`goal > 0` e `parent_category == null`):** A categoria contribui diretamente para o orçamento ou teto da meta especificada.
2. **Vinculada a uma Categoria Pai (`parent_category > 0` e `goal == null`):** A categoria atua como uma subcategoria (ex: `Alimentação` -> `Supermercado`).
3. **Proibido:** Criar categoria sem meta e sem pai, ou fornecendo ambos simultaneamente (`HTTP 400 - POSTUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ONLY_CAN_BE_CREATED_WITH_ONE_GOAL_OR_PARENT`).

```mermaid
flowchart TD
    User["Usuário no Frontend"] --> InputCat["Informa Nome, Descrição e Vínculo (Meta OU Categoria Pai)"]
    InputCat --> PostCat["POST /api/public/v1/User/category (Bearer JWT)"]
    
    PostCat --> ValAuth{"Token JWT Válido?"}
    ValAuth -->|Não| HTTP401["HTTP 401 Unauthorized"]
    ValAuth -->|Sim| FindUserCat["Localiza usuário por e-mail"]
    
    FindUserCat --> CheckExclusive{"Vínculo Exclusivo Válido?<br/>(Goal XOR ParentCategory)"}
    CheckExclusive -->|Não| HTTP400Excl["HTTP 400 Bad Request (Apenas um vínculo permitido)"]
    
    CheckExclusive -->|Sim| HasParent{"Informou ParentCategory?"}
    HasParent -->|Sim| ValParent{"ParentCategory existe e está ativa?"}
    ValParent -->|Não| HTTP404Parent["HTTP 404 Not Found (Categoria pai não encontrada)"]
    ValParent -->|Sim| CheckCatName
    HasParent -->|Não| CheckCatName
    
    CheckCatName{"Nome de categoria já ativo para o usuário?"}
    CheckCatName -->|Sim| HTTP400CatExists["HTTP 400 Bad Request (Categoria já existe)"]
    
    CheckCatName -->|Não| SaveCategory["Persiste em goals.category (CategoryModel.CreateCategory)"]
    SaveCategory --> HTTP200Cat["HTTP 200 OK (Categoria criada com sucesso)"]
```

### 2.1 Fluxo de Decisão — Atualização Parcial de Categoria (`PATCH /api/public/v1/User/category`)

Permite atualizar parcialmente `name`, `description`, `goal` ou `parent_category` de uma categoria ativa do usuário, mantendo `active = true`, exclusividade mútua estrita (XOR), posse de vínculos e proteção contra autorreferência e ciclos hierárquicos.

```mermaid
flowchart TD
    start_pc(["Início: Usuário solicita atualização parcial de categoria"]) --> input_pc[/Recebe PATCH /api/public/v1/User/category com Token JWT, id e campos opcionais/]
    input_pc --> val_pc{"Payload válido no PatchUserCategoryValidatorAsync? (id > 0, >= 1 campo, goal >= 0, parent >= 0, nunca ambos > 0)"}
    val_pc -->|"Não"| err_400_val_pc(["Fim: HTTP 400 Bad Request - Códigos 239..248"])
    val_pc -->|"Sim"| check_user_pc{"Usuário existe em user_details.user?"}

    check_user_pc -->|"Não"| err_404_user_pc(["Fim: HTTP 404 Not Found - 251 USER_NOT_FOUND"])
    check_user_pc -->|"Sim"| check_cat_pc{"Categoria ativa pertence ao usuário em goals.category?"}

    check_cat_pc -->|"Não"| err_404_cat_pc(["Fim: HTTP 404 Not Found - 252 CATEGORY_NOT_FOUND"])
    check_cat_pc -->|"Sim"| check_cat_dup{"Nome alterado colide com outra categoria ativa do usuário?"}

    check_cat_dup -->|"Sim"| err_400_dup_pc(["Fim: HTTP 400 Bad Request - 255 CATEGORY_ALREADY_EXIST"])
    check_cat_dup -->|"Não"| branch_rel{"Qual transição de vínculo foi informada em ResolveCategoryRelationAsync?"}

    branch_rel -->|"goal > 0"| check_goal_own{"Meta alvo existe e pertence ao usuário?"}
    check_goal_own -->|"Não"| err_404_goal_pc(["Fim: HTTP 404 Not Found - 253 GOAL_NOT_FOUND"])
    check_goal_own -->|"Sim"| set_goal_link["Define goal_id = goal.Id e limpa parent_category = null"]
    set_goal_link --> exec_upd_pc

    branch_rel -->|"parent_category > 0"| check_self{"parent_category == existingCategory.Id?"}
    check_self -->|"Sim"| err_400_self(["Fim: HTTP 400 Bad Request - 249 SELF_PARENT_NOT_ALLOWED"])
    check_self -->|"Não"| check_parent_own{"Categoria pai ativa existe e pertence ao usuário?"}
    check_parent_own -->|"Não"| err_404_parent_pc(["Fim: HTTP 404 Not Found - 254 PARENT_CATEGORY_NOT_FOUND"])
    check_parent_own -->|"Sim"| load_map[(Carrega mapa de pais via GetActiveCategoryParentMapByUserIdAsync)]
    load_map --> check_cycle{"HasCircularParent detectou ciclo ancestral até existingCategory.Id?"}
    check_cycle -->|"Sim"| err_400_cycle(["Fim: HTTP 400 Bad Request - 250 CIRCULAR_PARENT_NOT_ALLOWED"])
    check_cycle -->|"Não"| set_parent_link["Define parent_category = parent.Id e limpa goal_id = null"]
    set_parent_link --> exec_upd_pc

    branch_rel -->|"goal == 0 ou parent_category == 0"| clear_check{"Após limpar 0, exatamente um vínculo permanece ativo (XOR)?"}
    clear_check -->|"Não (ambos nulos ou ambos ativos)"| err_400_xor(["Fim: HTTP 400 Bad Request - 248 CATEGORY_ONLY_CAN_HAVE_ONE_GOAL_OR_PARENT"])
    clear_check -->|"Sim"| exec_upd_pc

    branch_rel -->|"Nenhum vínculo alterado"| exec_upd_pc[(Executa CategoryModel.UpdateCategoryAsync preservando active = true e atualizando updated_at)]

    exec_upd_pc --> check_rows_pc{"rowsAffected > 0?"}
    check_rows_pc -->|"Não"| err_400_upd_pc(["Fim: HTTP 400 Bad Request - 256 NOT_UPDATED"])
    check_rows_pc -->|"Sim"| end_ok_pc(["Fim: HTTP 200 OK - PatchUserCategoryResponse code 257"])
```

### 2.2 Fluxo de Decisão — Remoção Lógica de Categoria e Subcategorias (`DELETE /api/public/v1/User/category`)

Inativa a categoria alvo e recursivamente toda a subárvore de subcategorias filhas (`parent_category`) em lote (consulta única + travessia BFS segura contra ciclos), mantendo todas as transações financeiras vinculadas preservadas em `payment.transaction`.

```mermaid
flowchart TD
    start_del_cat(["Início: Usuário solicita remoção de categoria"]) --> input_del_cat[/"Recebe DELETE /api/public/v1/User/category?id=... com Token JWT"/]
    input_del_cat --> val_del_cat{"Parâmetros válidos no DeleteUserCategoryValidatorAsync? (email válido e id > 0)"}
    val_del_cat -->|"Não"| err_400_del_cat(["Fim: HTTP 400 Bad Request - Códigos 308..310"])
    val_del_cat -->|"Sim"| check_user_dc{"Usuário existe em user_details.user?"}

    check_user_dc -->|"Não"| err_404_user_dc(["Fim: HTTP 404 Not Found - 311 USER_NOT_FOUND"])
    check_user_dc -->|"Sim"| check_cat_dc{"Categoria ativa encontrada para id e user_id em goals.category?"}

    check_cat_dc -->|"Não"| err_404_cat_dc(["Fim: HTTP 404 Not Found - 312 CATEGORY_NOT_FOUND"])
    check_cat_dc -->|"Sim"| load_nodes_dc[("Carrega nós ativos do usuário em consulta única (GetActiveCategoryHierarchyNodesByUserIdAsync)")]

    load_nodes_dc --> bfs_cat["CollectCategorySubtreeIds coleta categoria alvo e todas as subcategorias descendentes (BFS)"]
    bfs_cat --> inact_subtree[("Inativa toda a subárvore em lote via CategoryModel.InactivateCategoriesByIdsAsync (active = false, updated_at)")]

    inact_subtree --> check_rows_dcat{"rowsAffected > 0?"}
    check_rows_dcat -->|"Não"| err_400_dcat(["Fim: HTTP 400 Bad Request - 313 NOT_DELETED"])
    check_rows_dcat -->|"Sim"| keep_tx_cat["Mantém transações em payment.transaction intactas"]
    keep_tx_cat --> end_ok_del_cat(["Fim: HTTP 200 OK - DeleteUserCategoryResponse code 314"])
```

---

## 🌳 3. Estrutura em Árvore e Consulta Paginada

Ao listar as categorias do usuário via `GET /api/public/v1/User/category`, o serviço realiza um `LEFT JOIN` entre `goals.category` e `goals.goals`:

```mermaid
graph TD
    subgraph Metas["Metas Financeiras (goals.goals)"]
        G1["Meta: Viagem Fim de Ano"]
        G2["Meta: Manutenção Veículo"]
    end

    subgraph Categorias["Categorias e Subcategorias (goals.category)"]
        C1["Categoria: Passagens Aéreas"] -->|goal_id| G1
        C2["Categoria: Hospedagem"] -->|goal_id| G1
        C3["Categoria: Transporte"] -->|goal_id| G2
        C4["Subcategoria: Combustível"] -->|parent_category| C3
        C5["Subcategoria: Pedágio"] -->|parent_category| C3
    end
```

### 🔍 Dados Retornados na Consulta (`UserCategoryView`):
- `id`: Identificador da categoria.
- `name` e `description`: Dados descritivos da categoria.
- `active`: Indicador se a categoria está em uso.
- `parent_category`: Identificador da categoria pai (caso seja subcategoria).
- `goal_name`: Nome da meta financeira associada (obtida via JOIN).
- `goal_description`: Descrição da meta financeira associada.
- `created_at` e `updated_at`: Carimbos de auditoria temporal.

---

## 📌 4. Tabelas do Esquema `goals` Utilizadas

- **`goals.goals`:**
  - `id`: Chave primária SERIAL.
  - `name`: Nome da meta (VARCHAR 150).
  - `description`: Detalhes do objetivo (VARCHAR 255).
  - `amount`: Valor monetário em centavos ou valor percentual.
  - `is_percent`: Flag booleano indicando se o valor representa percentual.
  - `expire_at`: Prazo final de atingimento da meta (DATE).
  - `user_id`: Identificador do usuário proprietário.
  - `active`: Estado ativo/inativo.
- **`goals.category`:**
  - `id`: Chave primária SERIAL.
  - `name`: Nome da categoria (VARCHAR 150).
  - `description`: Descrição (VARCHAR 255).
  - `user_id`: Usuário proprietário.
  - `goal_id`: Chave estrangeira referenciando `goals.goals(id)`.
  - `parent_category`: Chave auto-relacionada apontando para outra categoria.
  - `active`: Estado ativo/inativo.

---

## 🎯 5. Casos de Uso (Use Case Diagram — Módulo Goals & Categories)

```mermaid
flowchart LR
    actor_user["👤 Usuário Autenticado"]

    subgraph CoreGoalsSystem ["Sistema: Nievo EasyFin Core (Módulo Goals & Categories)"]
        uc_create_goal(["Criar Meta Financeira"])
        uc_list_goals(["Listar Metas Paginadas"])
        uc_update_goal(["Atualizar Meta Financeira (PATCH Parcial)"])
        uc_delete_goal(["Remover Meta Financeira"])
        uc_validate_pct(["Validar Teto Percentual (1..100) e Unicidade de Nome"])
        uc_create_category(["Criar Categoria Financeira"])
        uc_list_categories(["Listar Categorias e Subcategorias"])
        uc_update_category(["Atualizar Categoria Financeira (PATCH Parcial)"])
        uc_delete_category(["Remover Categoria e Subcategorias"])
        uc_enforce_xor(["Garantir Exclusividade Meta XOR Categoria Pai"])
        uc_prevent_cycle(["Prevenir Autorreferência e Ciclos Hierárquicos"])
        uc_preserve_active_g(["Preservar Estado Ativo na Edição"])
        uc_cascade_subtree(["Inativar Subárvore de Categorias em Lote (BFS)"])
        uc_preserve_tx(["Preservar Transações Financeiras Vinculadas"])

        uc_update_goal -.->|"<<include>>"| uc_validate_pct
        uc_update_goal -.->|"<<include>>"| uc_preserve_active_g
        uc_delete_goal -.->|"<<include>>"| uc_cascade_subtree
        uc_delete_goal -.->|"<<include>>"| uc_preserve_tx
        uc_create_category -.->|"<<include>>"| uc_enforce_xor
        uc_update_category -.->|"<<include>>"| uc_enforce_xor
        uc_update_category -.->|"<<include>>"| uc_prevent_cycle
        uc_update_category -.->|"<<include>>"| uc_preserve_active_g
        uc_delete_category -.->|"<<include>>"| uc_cascade_subtree
        uc_delete_category -.->|"<<include>>"| uc_preserve_tx
    end

    actor_user --- uc_create_goal
    actor_user --- uc_list_goals
    actor_user --- uc_update_goal
    actor_user --- uc_delete_goal
    actor_user --- uc_create_category
    actor_user --- uc_list_categories
    actor_user --- uc_update_category
    actor_user --- uc_delete_category
```

---

## 🏗️ 6. Diagrama de Classes (Atualização e Remoção de Metas e Categorias)

```mermaid
classDiagram
    direction TB

    class UserController {
        <<controller>>
        -ICoreUserService _userService
        -JsonWebTokenService _jsonWebTokenService
        +PatchUserGoal(authorization: string, request: PatchUserGoalRequest) Task~IActionResult~
        +DeleteUserGoal(authorization: string, request: DeleteUserGoalRequest) Task~IActionResult~
        +PatchUserCategory(authorization: string, request: PatchUserCategoryRequest) Task~IActionResult~
        +DeleteUserCategory(authorization: string, request: DeleteUserCategoryRequest) Task~IActionResult~
    }

    class ICoreUserService {
        <<interface>>
        +PatchUserGoal(request: PatchUserGoalRequest) Task~IActionResult~
        +DeleteUserGoal(request: DeleteUserGoalRequest) Task~IActionResult~
        +PatchUserCategory(request: PatchUserCategoryRequest) Task~IActionResult~
        +DeleteUserCategory(request: DeleteUserCategoryRequest) Task~IActionResult~
    }

    class CoreUserService {
        <<service>>
        -UserModel _userModel
        -GoalModel _goalModel
        -CategoryModel _categoryModel
        +PatchUserGoal(request: PatchUserGoalRequest) Task~IActionResult~
        +DeleteUserGoal(request: DeleteUserGoalRequest) Task~IActionResult~
        +PatchUserCategory(request: PatchUserCategoryRequest) Task~IActionResult~
        +DeleteUserCategory(request: DeleteUserCategoryRequest) Task~IActionResult~
        -ResolveCategoryRelationAsync(request: PatchUserCategoryRequest, existingCategory: CategoryEntity, userId: int) Task~Tuple~
        -HasCircularParent(categoryId: int, candidateParentId: int, parentMap: Dictionary~int, int?~) bool
        -CollectCategorySubtreeIds(rootCategoryIds: IEnumerable~int~, activeCategories: List~Tuple~) List~int~
    }

    class GoalModel {
        <<repository>>
        -CoreOrigin _CoreMainNodeDatabase
        -CoreReplica _CoreReplicaNodeDatabase
        +GetGoalValidByIdAndUserIdAsync(goalId: int, userId: int) Task~GoalEntity?~
        +GetGoalValidByUserAndNameExcludingIdAsync(userId: int, goalName: string, excludeGoalId: int) Task~GoalEntity?~
        +UpdateGoalAsync(goalId: int, userId: int, name: string, description: string?, amount: int, isPercent: bool, expireAt: DateTime) Task~bool~
        +InactivateGoalAsync(goalId: int, userId: int) Task~bool~
    }

    class GoalEntity {
        <<entity>>
        +int Id
        +string Name
        +string? Description
        +bool Active
        +int UserId
        +int Amount
        +bool IsPercent
        +DateTime ExpireAt
        +DateTime CreatedAt
        +DateTime? UpdatedAt
    }

    class CategoryModel {
        <<repository>>
        -CoreOrigin _CoreMainNodeDatabase
        -CoreReplica _CoreReplicaNodeDatabase
        +GetCategoryValidByIdAndUserIdAsync(categoryId: int, userId: int) Task~CategoryEntity?~
        +GetCategoryValidByNameAndUserIdExcludingIdAsync(name: string, userId: int, excludeCategoryId: int) Task~CategoryEntity?~
        +GetActiveCategoryParentMapByUserIdAsync(userId: int) Task~Dictionary~
        +GetActiveCategoryHierarchyNodesByUserIdAsync(userId: int) Task~List~Tuple~~
        +UpdateCategoryAsync(categoryId: int, userId: int, name: string, description: string?, goalId: int?, parentCategory: int?) Task~bool~
        +InactivateCategoriesByIdsAsync(userId: int, categoryIds: List~int~) Task~int~
    }

    class CategoryEntity {
        <<entity>>
        +int Id
        +string Name
        +string? Description
        +bool Active
        +int UserId
        +int? GoalId
        +int? ParentCategory
        +DateTime CreatedAt
        +DateTime? UpdatedAt
    }

    class PatchUserGoalRequest {
        <<dto>>
        +int Id
        +string? Name
        +string? Description
        +int? Amount
        +DateTime? ExpireAt
        +bool? IsPercent
    }

    class PatchUserGoalValidatorAsync {
        <<validator>>
        +ValidateAsync(request: PatchUserGoalRequest) Task~ValidationResult~
        -HasAtLeastOneUpdatableField(request: PatchUserGoalRequest) bool
        -ValidateExpireAt(expireAt: DateTime) bool
    }

    class PatchUserGoalResponse {
        <<dto>>
        +int Code
        +string Message
    }

    class DeleteUserGoalRequest {
        <<dto>>
        +int Id
    }

    class DeleteUserGoalValidatorAsync {
        <<validator>>
        +ValidateAsync(request: DeleteUserGoalRequest) Task~ValidationResult~
    }

    class DeleteUserGoalResponse {
        <<dto>>
        +int Code
        +string Message
    }

    class PatchUserCategoryRequest {
        <<dto>>
        +int Id
        +string? Name
        +string? Description
        +int? Goal
        +int? ParentCategory
    }

    class PatchUserCategoryValidatorAsync {
        <<validator>>
        +ValidateAsync(request: PatchUserCategoryRequest) Task~ValidationResult~
        -HasAtLeastOneUpdatableField(request: PatchUserCategoryRequest) bool
    }

    class PatchUserCategoryResponse {
        <<dto>>
        +int Code
        +string Message
    }

    class DeleteUserCategoryRequest {
        <<dto>>
        +int Id
    }

    class DeleteUserCategoryValidatorAsync {
        <<validator>>
        +ValidateAsync(request: DeleteUserCategoryRequest) Task~ValidationResult~
    }

    class DeleteUserCategoryResponse {
        <<dto>>
        +int Code
        +string Message
    }

    class EnumErrosApi {
        <<enumeration>>
        +PATCHUSERGOALASYNC_CORESERVICE_400_EMPTY_EMAIL = 224
        +PATCHUSERGOALASYNC_CORESERVICE_200_UPDATED = 238
        +PATCHUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_EMAIL = 239
        +PATCHUSERCATEGORYASYNC_CORESERVICE_200_UPDATED = 257
        +DELETEUSERGOALASYNC_CORESERVICE_400_EMPTY_EMAIL = 301
        +DELETEUSERGOALASYNC_CORESERVICE_200_DELETED = 307
        +DELETEUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_EMAIL = 308
        +DELETEUSERCATEGORYASYNC_CORESERVICE_200_DELETED = 314
        +GETUSERGOALASYNC_CORESERVICE_200_SUCCESS = 335
        +GETUSERCATEGORYASYNC_CORESERVICE_200_SUCCESS = 336
    }

    UserController --> ICoreUserService : delegates
    CoreUserService ..|> ICoreUserService : implements
    CoreUserService --> GoalModel : uses
    CoreUserService --> CategoryModel : uses
    GoalEntity <|-- GoalModel : inherits
    CategoryEntity <|-- CategoryModel : inherits
    CoreUserService ..> PatchUserGoalRequest : receives
    CoreUserService ..> PatchUserGoalValidatorAsync : validates with
    CoreUserService ..> PatchUserGoalResponse : returns
    CoreUserService ..> DeleteUserGoalRequest : receives
    CoreUserService ..> DeleteUserGoalValidatorAsync : validates with
    CoreUserService ..> DeleteUserGoalResponse : returns
    CoreUserService ..> PatchUserCategoryRequest : receives
    CoreUserService ..> PatchUserCategoryValidatorAsync : validates with
    CoreUserService ..> PatchUserCategoryResponse : returns
    CoreUserService ..> DeleteUserCategoryRequest : receives
    CoreUserService ..> DeleteUserCategoryValidatorAsync : validates with
    CoreUserService ..> DeleteUserCategoryResponse : returns
    CoreUserService ..> EnumErrosApi : maps codes
```
