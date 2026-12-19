using ProjectAutoschool.Entities.Forms;
using ProjectAutoschool.Repositories;
using ProjectAutoschool.Repositories.Implementations;
using ProjectAutoschool;

using System;
using System.Windows.Forms;
using Unity;
using Unity.Lifetime;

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

            // Репозитории (заглушки)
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

            // Главная форма
            container.RegisterType<MainForm>(new TransientLifetimeManager());

            // Формы справочников
            container.RegisterType<FormStudents>(new TransientLifetimeManager());
            container.RegisterType<FormStudent>(new TransientLifetimeManager());
            container.RegisterType<FormStudyGroups>(new TransientLifetimeManager());
            container.RegisterType<FormStudyGroup>(new TransientLifetimeManager());
            container.RegisterType<FormInstructors>(new TransientLifetimeManager());
            container.RegisterType<FormInstructor>(new TransientLifetimeManager());

            // Формы операций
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