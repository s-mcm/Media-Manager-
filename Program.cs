// See https://aka.ms/new-console-template for more information

using MediaDevices;
using MediaManager.Logging;
using MediaManager.Menu;
using MediaManager.Menu.Commands;
using System.IO;
using System.Reflection;




LogLevel logLevel = LogLevel.Info;
ILogger logger = new ConsoleLogger(logLevel);

Console.Title = "Media Manager";

MenuManager menu = new MenuManager(logger,
            new List<IMenuCommand>
            {
                new CommandDownloadFromIPhone(logger),
                new CommandCompareDuplicateFolder(logger),
                new CommandRenamePhotos(logger),
                new CommandExit(),
            });

menu.Run();






/*
PhotoRenamer renamer = new PhotoRenamer(folderPath);
renamer.RenameFiles();
Console.WriteLine("✅ All files renamed!"); //*/
