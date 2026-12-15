namespace MovieContracts;

public interface IServiceManager
{
    IMovieService MovieService { get; }
    IActorService ActorService { get; }
    IReviewService ReviewService { get; }
    IReportService ReportService { get; }
}