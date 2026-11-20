"""add new user prop for budget alert

Revision ID: 85784eaa0427
Revises: 97a41fbcfa8f
Create Date: 2026-11-20 15:18:06.709701

"""
from typing import Sequence, Union

from alembic import op
import sqlalchemy as sa


# revision identifiers, used by Alembic.
revision: str = '85784eaa0427'
down_revision: Union[str, Sequence[str], None] = '97a41fbcfa8f'
branch_labels: Union[str, Sequence[str], None] = None
depends_on: Union[str, Sequence[str], None] = None



def upgrade() -> None:
    """Upgrade schema."""
    op.execute("""
        ALTER TABLE user_details.user ADD budget_warning bool DEFAULT false NOT NULL;
    """)
    pass


def downgrade() -> None:
    """Downgrade schema."""
    op.execute("""
            ALTER TABLE user_details.user DROP COLUMN budget_warning;
    """)
    pass

