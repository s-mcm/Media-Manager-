// See https://aka.ms/new-console-template for more information

using MediaDevices;
using MediaManager;
using MediaManager.Logging;
using System.IO;
using System.Reflection;



string destinationFolder = @"D:\.Backups\fucking photos";
string folderOne = @"D:\.Backups\fucking photos\.temp photos iphone 12 (dont delete cuz fucked up)";
string folderTwo = @"D:\.Backups\fucking photos\.temp iphone 12 photos - Copy";

LogLevel logLevel = LogLevel.Info;







ILogger logger = new ConsoleLogger(logLevel);
/*
iPhoneManager manager = new iPhoneManager(logger);

manager.SetDestinationFolder(destinationFolder);

manager.ProcessAllFolderRecursive();


manager.Disconnect();
*/



var comparer = new FolderComparer(logger, destinationFolder, folderOne, folderTwo);
comparer.CompareFolders();











/*
PhotoRenamer renamer = new PhotoRenamer(folderPath);
renamer.RenameFiles();
Console.WriteLine("✅ All files renamed!"); //*/
