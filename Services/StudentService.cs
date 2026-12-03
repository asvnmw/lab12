   using Grpc.Core;
   using GrpcBackend; // Убедитесь, что пространство имен совпадает с option csharp_namespace

   namespace GrpcBackend.Services
   {
       public class StudentService : StudentService.StudentServiceBase
       {
           public override Task<StudentReply> GetStudent(StudentRequest request, ServerCallContext context)
           {
               return Task.FromResult(new StudentReply
               {
                   Name = "Иванов Иван",
                   Group = "БИСТ-25-1"
               });
           }
       }
   }