using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CmnDxlib
{
    public static class FileFunc
    {

        //ユーザフォルダをフルパスで取得、無ければ作成
        public static string GetAppDataLocalFolder()
        {
            string folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appName = Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly().Location);
            folder = Path.Combine(folder, appName);
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            return folder;
        }

        public static string ResourceToFile(Assembly assm, string resourcesFileName, string fileName = "")
        {
            string fullPathName = string.Empty;

            try
            {
                byte[] data;

                //Assembly assm = Assembly.GetExecutingAssembly();
                using (Stream stream = assm.GetManifestResourceStream(resourcesFileName))
                {
                    using (BinaryReader reader = new BinaryReader(stream))
                    {
                        data = reader.ReadBytes((int)stream.Length);
                    }
                }

                string folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string appName = Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly().Location);
                folder = Path.Combine(folder, appName);
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                if (fileName.Length == 0)
                {
                    fullPathName = Path.Combine(folder, Path.GetRandomFileName());
                }
                else
                {
                    fullPathName = Path.Combine(folder, fileName);
                }

                using (Stream stream = File.OpenWrite(fullPathName))
                {
                    // streamに書き込むためのBinaryWriterを作成
                    using (BinaryWriter writer = new BinaryWriter(stream))
                    {
                        writer.Write(data);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }

            return fullPathName;
        }

        public static void SaveFastUshort(string filePath, ushort[,,] ushorts)
        {
            int xLen = ushorts.GetLength(0);
            int yLen = ushorts.GetLength(1);
            int zLen = ushorts.GetLength(2);

            ushort[] flat = new ushort[xLen * yLen * zLen];
            int index = 0;

            foreach (var val in ushorts)
            {
                flat[index++] = val;
            }

            using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var bw = new BinaryWriter(fs))
            {
                bw.Write(xLen);
                bw.Write(yLen);
                bw.Write(zLen);

                // ushort配列を一括コピー
                byte[] buffer = new byte[flat.Length * sizeof(ushort)];
                Buffer.BlockCopy(flat, 0, buffer, 0, buffer.Length);
                bw.Write(buffer);
            }
        }

        public static ushort[,,] LoadFastUshort(string filePath)
        {
            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var br = new BinaryReader(fs))
            {
                int xLen = br.ReadInt32();
                int yLen = br.ReadInt32();
                int zLen = br.ReadInt32();

                int total = xLen * yLen * zLen;
                byte[] buffer = br.ReadBytes(total * sizeof(ushort));
                ushort[] flat = new ushort[total];
                Buffer.BlockCopy(buffer, 0, flat, 0, buffer.Length);

                var blockIds = new ushort[xLen, yLen, zLen];
                int index = 0;
                for (int x = 0; x < xLen; x++)
                {
                    for (int y = 0; y < yLen; y++)
                    {
                        for (int z = 0; z < zLen; z++)
                        {
                            blockIds[x, y, z] = flat[index++];
                        }
                    }
                }

                return blockIds;
            }
        }
    }
}
