using ApiTutorials.Repositories.AuthRepositories;
using ApiTutorials.Repositories.CourseRegistrationRespositories;
using ApiTutorials.Repositories.CourseRespositories;
using ApiTutorials.Repositories.StudentRepositories;
using ApiTutorials.Repositories.TeacherRepositories;

namespace ApiTutorials.Repositories.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IStudentRepository Students { get; }
        ICourseRepository Courses { get; }
        ICourseRegistrationRepository CoursesRegistration { get; }
        IAuthRepository AuthRepository { get; }
        ITeacherRepository Teachers { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
