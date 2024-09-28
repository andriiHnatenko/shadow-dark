using System.Linq.Expressions;

namespace ShadowDark.Core;

public interface IDataProvider<TModel> where TModel : class
{
    Task<TModel> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ICollection<TModel>> GetAsync(int skip, int take, Expression<Func<TModel, bool>>? condition = null, CancellationToken cancellationToken = default);
}
