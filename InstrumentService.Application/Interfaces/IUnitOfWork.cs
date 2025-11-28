namespace InstrumentService.Application.Interfaces
{
    /// <summary>
    ///     Interface for uow.
    /// </summary>
    public interface IUnitOfWork
    {
        /// <summary>
        ///     Saves the changes asynchronous.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns></returns>
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
