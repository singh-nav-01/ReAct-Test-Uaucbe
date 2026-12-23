namespace Petronas.Model
{
    public interface IMdEntityBase : IEntityBase
    {
        bool IsActive { get; set; }
    }
}