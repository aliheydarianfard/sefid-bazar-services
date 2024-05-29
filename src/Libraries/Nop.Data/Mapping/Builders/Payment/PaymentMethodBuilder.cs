using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Payments;
using Nop.Core.Domain.Topics;

namespace Nop.Data.Mapping.Builders.Payment
{
    internal class PaymentMethodBuilder : NopEntityBuilder<PaymentMethod>
    {
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                      .WithColumn(nameof(PaymentMethod.Name)).AsString(400).NotNullable()
                      .WithColumn(nameof(PaymentMethod.Description)).AsString(400).NotNullable();
        }
    }
}
