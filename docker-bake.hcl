group "default" {
  targets = ["analytics", "auth", "core", "web"]
}

target "analytics" {
  target = "runner_analytics"
  tags   = ["nievo-analytics:latest"]
}

target "auth" {
  target = "runner_auth"
  tags   = ["nievo-auth:latest"]
}

target "core" {
  target = "runner_core"
  tags   = ["nievo-core:latest"]
}

target "web" {
  target = "runner_web"
  tags   = ["nievo-web:latest"]
}

target "alembic_core" {
  target = "runner_alembic_core_upgrade"
  tags   = ["runner-alembic-core-upgrade:latest"]
}

target "alembic_auth" {
  target = "runner_alembic_auth_upgrade"
  tags   = ["runner-alembic-auth-upgrade:latest"]
}