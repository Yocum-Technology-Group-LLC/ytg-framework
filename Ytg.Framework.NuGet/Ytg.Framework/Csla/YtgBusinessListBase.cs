using Csla;
using System.Collections.Generic;

namespace Ytg.Framework.Csla;

public class YtgBusinessListBase<TList, TElement, TUserId> :
    BusinessListBase<YtgBusinessListBase<TList, TElement, TUserId>, TElement>,
    IYtgBusinessListBase<TElement, TUserId>
    where TElement : IBusinessBase
{
    protected internal virtual void FetchChildren<TDto>(IEnumerable<TDto> children, 
        [Inject]IChildDataPortal<TElement> childDataPortal)
    {
        if (children is null)
            return;

        var raiseListChangedEvents = this.RaiseListChangedEvents;
        this.RaiseListChangedEvents = false;

        foreach (var dto in children)
        {
            Add(childDataPortal.FetchChild(dto));
        }

        this.RaiseListChangedEvents = raiseListChangedEvents;
    }
}