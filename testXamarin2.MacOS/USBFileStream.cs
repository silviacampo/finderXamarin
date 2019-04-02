using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace testXamarin.MacOS
{
    public class USBFileStream: FileStream
    {
        public USBFileStream(string path, FileMode mode, FileAccess access, FileShare share): base(path,mode,access,share)
        {
            AllowClose = true;
        }

        public bool AllowClose { get; set; }

        public override void Close()
        {
            //if (AllowClose)
                base.Close();
        }

    }
}
