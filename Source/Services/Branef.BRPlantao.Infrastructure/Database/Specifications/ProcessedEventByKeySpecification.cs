using Branef.BRPlantao.Domain.ProcessedEvents;
using Conecti.Data.Specification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Branef.BRPlantao.Infrastructure.Database.Specifications
{
    public class ProcessedEventByKeySpecification : Specification<ProcessedEvent>
    {
        private readonly string _messageId;
        private readonly string _source;

        public ProcessedEventByKeySpecification()
        {
        }

        public ProcessedEventByKeySpecification(string messageId, string source)
        {
            _messageId = messageId;
            _source = source;
        }

        public override Expression<Func<ProcessedEvent, bool>> SatisfiedBy() => x => x.MessageId == _messageId && x.Source == _source;
    }
}
