using MovieContracts;
using MovieCore.DomainContracts;

namespace MovieServices;

public sealed class ServiceManager : IServiceManager
{
    public IMovieService MovieService { get; }
    public IActorService ActorService { get; }
    public IReviewService ReviewService { get; }
    public IReportService ReportService { get; }

    public ServiceManager(IUnitOfWork unitOfWork)
    {
        MovieService = new MovieService(unitOfWork);
        ActorService = new ActorService(unitOfWork);
        ReviewService = new ReviewService(unitOfWork);
        ReportService = new ReportService(unitOfWork);
    }
}