using WarehouseModule.Domain.Errors;
using WarehouseModule.Domain.Validations;
namespace WarehouseModule.Domain.Entities;

public class LocationTypeRule
{
    public Guid ParentTypeId { get; private set; }
    public Guid ChildTypeId { get; private set; }

    protected LocationTypeRule() { }

    internal LocationTypeRule(Guid parentTypeId, Guid childTypeId)
    {
        if (!LocationTypeRuleValidator.IsParentTypeIdValid(parentTypeId))
            throw LocationTypeRuleErrors.InvalidParentTypeId();
        if (!LocationTypeRuleValidator.IsChildTypeIdValid(childTypeId))
            throw LocationTypeRuleErrors.InvalidChildTypeId();

        ParentTypeId = parentTypeId;
        ChildTypeId = childTypeId;
    }
}