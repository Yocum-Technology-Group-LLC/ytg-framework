namespace Ytg.Framework.Rules.CheckExists;

public interface ICheckExistsCommandFactory<TUserId, TDal> where TDal : ICheckExistsDal
{
    ICheckExistsCommand<TUserId, TDal> Execute(object key);
}
