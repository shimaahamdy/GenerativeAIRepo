//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace GenAIDemoAiAgentFrameWork._03_ToolCalling.AdvancedToolCallilngMiddleWaresCustome.Tools
//{
//    // define class to deal with folders and files 
//    internal class FileSystemTools
//    {
//        // define root folder
//        internal string RootFolder { get; set; }

//        internal FileSystemTools()
//        {
//            RootFolder = @"D:\FunctionCallingExample";

//            // check if folder not exist create it
//            if (!Directory.Exists(RootFolder))
//            {
//                Directory.CreateDirectory(RootFolder);
//            }
//        }

//        // return path of root folder
//        [ToolSafety(ToolSafetyLevel.Safe)]
//        internal string GetRootFolder()
//        {
//            return RootFolder;
//        }

//        // method that create new folder using path
//        [ToolSafety(ToolSafetyLevel.Safe)]
//        internal void CreateFolder(string folderPath)
//        {
//            Guard(folderPath);
//            Directory.CreateDirectory(folderPath);
//        }

//        [ToolSafety(ToolSafetyLevel.Safe)]
//        internal void CreateFile(string filePath, string content)
//        {
//            // check file path 
//            Guard(filePath);
//            // create or rewirte file with content
//            File.WriteAllText(filePath, content);
//        }

//        [ToolSafety(ToolSafetyLevel.Safe)]
//        // method return content of file
//        internal string GetContentOfFile(string filePath)
//        {
//            Guard(filePath);
//            // read data from file using path file
//            return File.ReadAllText(filePath);
//        }


//        // change file path
//        [ToolSafety(ToolSafetyLevel.Sensitive)]
//        internal void MoveFile(string sourceFilePath, string targetFilePath)
//        {
//            Guard(sourceFilePath);
//            Guard(targetFilePath);

//            //move file to new path
//            File.Move(sourceFilePath, targetFilePath);
//        }

//        [ToolSafety(ToolSafetyLevel.Sensitive)]
//        internal void MoveFolder(string sourceFolderPath, string targetFolderPath)
//        {
//            Guard(sourceFolderPath);
//            Guard(targetFolderPath);
//            Directory.Move(sourceFolderPath, targetFolderPath);
//        }
//        [ToolSafety(ToolSafetyLevel.Safe)]
//        internal string[] GetFiles(string folderPath)
//        {
//            // vaildate allowed path 
//            Guard(folderPath);

//            // return list of files in the folder
//            return Directory.GetFiles(folderPath);
//        }

//        [ToolSafety(ToolSafetyLevel.Safe)]
//        internal string[] GetFolders(string folderPath)
//        {
//            Guard(folderPath);
//            // return folders in the path
//            return Directory.GetDirectories(folderPath);
//        }

//        [ToolSafety(ToolSafetyLevel.Sensitive)]
//        internal void DeleteFolder(string folderPath)
//        {
//            // if it is our root folder prevent delete
//            if (folderPath == RootFolder)
//            {
//                throw new Exception("You are not allowed to delete the Root Folder");
//            }


//            Guard(folderPath);

//            // delete folder
//            Directory.Delete(folderPath);
//        }



//        [ToolSafety(ToolSafetyLevel.Sensitive)]
//        internal void DeleteFile(string filePath)
//        {
//            Guard(filePath);
//            File.Delete(filePath);
//        }

//        // check if path of folder in root path 
//        // prevent to mainpulate of others folders
//        private void Guard(string folderPath)
//        {
//            if (!folderPath.StartsWith(RootFolder))
//            {
//                throw new Exception("No you don't!");
//            }
//        }
//    }
//}
