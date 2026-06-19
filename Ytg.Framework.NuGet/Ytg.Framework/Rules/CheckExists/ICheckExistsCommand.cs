using Ytg.Framework.Csla;

namespace Ytg.Framework.Rules.CheckExists;

public interface ICheckExistsCommand<TUserId, TDal> : IYtgCommandBase<TUserId> where TDal : ICheckExistsDal
{
    object? Key { get; }
    bool Exists { get; }
}
