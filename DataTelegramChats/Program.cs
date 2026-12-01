using DataTelegramChats.Classes;
using Microsoft.Extensions.DependencyInjection;
using DataTelegramChats.Interfaces;
using Microsoft.Extensions.Hosting;
using DataTelegramChats.Properties;
using System;
using System.Windows.Forms;

namespace DataTelegramChats
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            var host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // Регистрация типизированного клиента: в OllamaClient будет внедрён настроенный HttpClient.
                services.AddHttpClient<IOllamaMethods, OllamaMethods>(client =>
                {
                    client.BaseAddress = new Uri(Resources.BaseAdress);
                    client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
                    client.Timeout = TimeSpan.FromSeconds(60);
                });

                // Core / domain services
                services.AddSingleton<ITelegramClient, TelegramLogin>(); // singleton для состояния клиента
                services.AddTransient<ITelegramData, TelegramData>();
                services.AddTransient<IMessageExport, ExportMessage>();
                services.AddTransient<IMessageLoader, MessageLoader>();
                services.AddTransient<ISendAnalyze, SendAnalyze>();

                // Фабрики для создания форм
                services.AddSingleton<IExportFormFactory, Factories.ExportFormFactory>();
                services.AddSingleton<IAnalysisFormFactory, Factories.AnalysisFormFactory>();
                services.AddTransient<IMainFormFactory, MainFormFactory>();

                // Формы
                services.AddTransient<AuthorizationForm>();
                services.AddTransient<MainForm>();
                services.AddTransient<ExportForm>();
                services.AddTransient<AnalysisForm>();
            })
            .Build();

            // Используем один построенный контейнер (host.Services) — раньше создавался второй пустой ServiceCollection.
            var provider = host.Services;

            // Запускаем форму авторизации через DI
            var authForm = provider.GetRequiredService<AuthorizationForm>();
            Application.Run(authForm);
        }
    }
}