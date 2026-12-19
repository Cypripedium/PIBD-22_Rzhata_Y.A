using ProjectAutoschool.Entities.Forms;
using ProjectAutoschool.Repositories;
using ProjectAutoschool.Repositories.Implementations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ProjectAutoschool;

using Serilog;
using System;
using System.Windows.Forms;
using Unity;
using Unity.Lifetime;
using Unity.Microsoft.Logging;

namespace ProjectAutoschool
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(CreateContainer().Resolve<MainForm>());
        }

        private static IUnityContainer CreateContainer()
        {
            var container = new UnityContainer();

            // Настройка конфигурации
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Настройка логгера Serilog
            var loggerFactory = new LoggerFactory();
            loggerFactory.AddSerilog(new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger());

            // Регистрация в контейнере
            container.AddExtension(new LoggingExtension(loggerFactory));
            container.RegisterInstance<IConfiguration>(configuration);
            container.RegisterType<IConnectionString, AppConnectionString>(
                new SingletonLifetimeManager());

            // Репозитории (заглушки заменяем на реальные)
            container.RegisterType<IStudentRepository, StudentRepository>(
                new TransientLifetimeManager());
            container.RegisterType<IStudyGroupRepository, StudyGroupRepository>(
                new TransientLifetimeManager());
            container.RegisterType<IInstructorRepository, InstructorRepository>(
                new TransientLifetimeManager());
            container.RegisterType<IPaymentRepository, PaymentRepository>(
                new TransientLifetimeManager());
            container.RegisterType<IInternalExamRepository, InternalExamRepository>(
                new TransientLifetimeManager());
            container.RegisterType<IGIBDDStatementRepository, GIBDDStatementRepository>(
                new TransientLifetimeManager());

            // Формы
            container.RegisterType<MainForm>(new TransientLifetimeManager());
            container.RegisterType<FormStudents>(new TransientLifetimeManager());
            container.RegisterType<FormStudent>(new TransientLifetimeManager());
            container.RegisterType<FormStudyGroups>(new TransientLifetimeManager());
            container.RegisterType<FormStudyGroup>(new TransientLifetimeManager());
            container.RegisterType<FormInstructors>(new TransientLifetimeManager());
            container.RegisterType<FormInstructor>(new TransientLifetimeManager());
            container.RegisterType<FormPayments>(new TransientLifetimeManager());
            container.RegisterType<FormPayment>(new TransientLifetimeManager());
            container.RegisterType<FormInternalExams>(new TransientLifetimeManager());
            container.RegisterType<FormInternalExam>(new TransientLifetimeManager());
            container.RegisterType<FormTrafficPolice>(new TransientLifetimeManager());
            container.RegisterType<FormTrafficPoliceStatement>(new TransientLifetimeManager());

            return container;
        }
    }
}