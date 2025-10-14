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
                new CommandDownloadFromIPhone(),
                new CommandCompareDuplicateFolder(),
                new CommandRenamePhotos(),
                new CommandExit(),
            });

menu.Run();









string destinationFolder = @"D:\.Backups\fucking photos";
string folderOne = @"D:\.Backups\fucking photos\.temp photos iphone 12 (dont delete cuz fucked up)";
string folderTwo = @"D:\.Backups\fucking photos\.temp iphone 12 photos - Copy";


/*
iPhoneManager manager = new iPhoneManager(logger);

manager.SetDestinationFolder(destinationFolder);

manager.ProcessAllFolderRecursive();


manager.Disconnect();
*/


/*
var comparer = new FolderComparer(logger, destinationFolder, folderOne, folderTwo);
comparer.CompareFolders();
*/



/*
PhotoRenamer renamer = new PhotoRenamer(folderPath);
renamer.RenameFiles();
Console.WriteLine("✅ All files renamed!"); //*/
