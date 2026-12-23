using System.Data.Entity.Validation;
using System.Text;

namespace Petronas.Core.Exception
{
    //http://stackoverflow.com/questions/7795300/validation-failed-for-one-or-more-entities-see-entityvalidationerrors-propert
    public class FormattedDbEntityValidationException : System.Exception
    {
        public FormattedDbEntityValidationException(System.Exception innerException) :
            base(null, innerException)
        {
        }

        public override string Message
        {
            get
            {
                var innerException = InnerException as DbEntityValidationException;
                if (innerException == null) return base.Message;

                var sb = new StringBuilder();
                sb.AppendLine();
                sb.AppendLine();

                foreach (var eve in innerException.EntityValidationErrors)
                {
                    sb.AppendLine(
                        $"- Entity of type \"{eve.Entry.Entity.GetType().FullName}\" in state \"{eve.Entry.State}\" has the following validation errors:");
                    foreach (var ve in eve.ValidationErrors)
                    {
                        sb.AppendLine(
                            $"-- Property: \"{ve.PropertyName}\", Value: \"{eve.Entry.CurrentValues.GetValue<object>(ve.PropertyName)}\", Error: \"{ve.ErrorMessage}\"");
                    }
                }
                sb.AppendLine();

                return sb.ToString();
            }
        }
    }
}