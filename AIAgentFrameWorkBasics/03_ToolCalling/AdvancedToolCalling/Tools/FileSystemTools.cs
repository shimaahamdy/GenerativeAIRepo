using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenAIDemoAiAgentFrameWork._03_ToolCalling.AdvancedToolCallilng.Tools
{
    // define class to deal with folders and files 
    public class FileSystemTools
    {
        // define root folder
        public string RootFolder { get; set; }

        public FileSystemTools()
        {
            RootFolder = @"D:\FunctionCallingExample";

            // check if folder not exist create it
            if (!Directory.Exists(RootFolder))
            {
                Directory.CreateDirectory(RootFolder);
            }
        }

        // return path of root folder
        
        public string GetRootFolder()
        {
            return RootFolder;
        }

        // method that create new folder using path
        
        public void CreateFolder(string folderPath)
        {
            Guard(folderPath);
            Directory.CreateDirectory(folderPath);
        }

        
        public void CreateFile(string filePath, string content)
        {
            // check file path 
            Guard(filePath);
            // create or rewirte file with content
            File.WriteAllText(filePath, content);
        }

        
        // method return content of file
        public string GetContentOfFile(string filePath)
        {
            Guard(filePath);
            // read data from file using path file
            return File.ReadAllText(filePath);
        }


        // change file path
        
        public void MoveFile(string sourceFilePath, string targetFilePath)
        {
            Guard(sourceFilePath);
            Guard(targetFilePath);

            //move file to new path
            File.Move(sourceFilePath, targetFilePath);
        }

        
        public void MoveFolder(string sourceFolderPath, string targetFolderPath)
        {
            Guard(sourceFolderPath);
            Guard(targetFolderPath);
            Directory.Move(sourceFolderPath, targetFolderPath);
        }
        
        public string[] GetFiles(string folderPath)
        {
            // vaildate allowed path 
            Guard(folderPath);

            // return list of files in the folder
            return Directory.GetFiles(folderPath);
        }

        
        public string[] GetFolders(string folderPath)
        {
            Guard(folderPath);
            // return folders in the path
            return Directory.GetDirectories(folderPath);
        }

        
        public void DeleteFolder(string folderPath)
        {
            // if it is our root folder prevent delete
            if (folderPath == RootFolder)
            {
                throw new Exception("You are not allowed to delete the Root Folder");
            }


            Guard(folderPath);

            // delete folder
            Directory.Delete(folderPath);
        }



        
        public void DeleteFile(string filePath)
        {
            Guard(filePath);
            File.Delete(filePath);
        }

        // check if path of folder in root path 
        // prevent to mainpulate of others folders
        private void Guard(string folderPath)
        {
            if (!folderPath.StartsWith(RootFolder))
            {
                throw new Exception("No you don't!");
            }
        }
    }
}
