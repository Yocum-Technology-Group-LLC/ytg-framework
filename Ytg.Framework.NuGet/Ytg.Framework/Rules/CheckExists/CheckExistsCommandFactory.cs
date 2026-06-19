using Csla;
using Ytg.Framework.Csla;

namespace Ytg.Framework.Rules.CheckExists;

public class CheckExistsCommandFactory<TUserId, TDal>
    : YtgCommandFactory, ICheckExistsCommandFactory<TUserId, TDal>
    where TDal : ICheckExistsDal
{
    private readonly IDataPortal<CheckExistsCommand<TUserId, TDal>> _dataPortal;

    public CheckExistsCommandFactory(
        IDataPortalFactory dataPortalFactory,
        ApplicationContext applicationContext)
        : base(applicationContext)
    {
        _dataPortal = dataPortalFactory.GetPortal<CheckExistsCommand<TUserId, TDal>>();
    }

    public ICheckExistsCommand<TUserId, TDal> Execute(object key)
    {
        return _dataPortal.Execute(key);
    }
}
