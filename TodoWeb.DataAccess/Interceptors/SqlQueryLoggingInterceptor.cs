using System.Data.Common;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ToDoApp.Infrastructure.Interceptors
{
    //Log lại những câu query có thời gian thực thi hơn 1s
    public class SqlQueryLoggingInterceptor : DbCommandInterceptor
    {
        private Stopwatch stopWatch = new Stopwatch();
        public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
        {

            stopWatch.Start();
            // sth...



            using StreamWriter writer = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sqllog.txt"));
            // có using xài xong tự xóa
            writer.WriteLine(command.CommandText);
            return base.ReaderExecuting(command, eventData, result);
        }

        public override DbDataReader ReaderExecuted(DbCommand command, CommandExecutedEventData eventData, DbDataReader result)
        {
            stopWatch.Stop();
            var miliseconds = stopWatch.ElapsedMilliseconds; //10000
            using StreamWriter writer = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sqllog.txt"));

            if (miliseconds > 100) writer.WriteLine(command.CommandText);

            return base.ReaderExecuted(command, eventData, result);
        }
    }
}
