using Grpc.Core;
using GrpcBackend;

namespace GrpcBackend.Services
{
    public class StudentServiceImpl : StudentService.StudentServiceBase
    {
        public override Task<StudentReply> GetStudent(StudentRequest request, ServerCallContext context)
        {
            return Task.FromResult(new StudentReply
            {
                Name = "Горохова Анастасия",
                Group = "БИСТ-24-2"
            });
        }
    }
}
