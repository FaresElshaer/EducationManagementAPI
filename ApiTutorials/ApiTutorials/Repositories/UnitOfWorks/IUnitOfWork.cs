using EducationManagementAPIs.Repositories.CourseRegistrationRespositories;
using EducationManagementAPIs.Repositories.CourseRespositories;
using EducationManagementAPIs.Repositories.StudentRepositories;
using EducationManagementAPIs.Repositories.TeacherRepositories;

namespace EducationManagementAPIs.Repositories.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IStudentRepository Students { get; }
        ICourseRepository Courses { get; }
        ICourseRegistrationRepository CoursesRegistration { get; }
        ITeacherRepository Teachers { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
