using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.InteropServices;

namespace Petronas.Core.Helpers
{
    public static class FileHelper
    {
        [DllImport(@"urlmon.dll", CharSet = CharSet.Auto)]
        private extern static UInt32 FindMimeFromData(
            UInt32 pBC,
            [MarshalAs(UnmanagedType.LPStr)] String pwzUrl,
            [MarshalAs(UnmanagedType.LPArray)] byte[] pBuffer,
            UInt32 cbSize,
            [MarshalAs(UnmanagedType.LPStr)] String pwzMimeProposed,
            UInt32 dwMimeFlags,
            out UInt32 ppwzMimeOut,
            UInt32 dwReserverd
        );

        [SuppressMessage("Microsoft.Security", "CA2122:DoNotIndirectlyExposeMethodsWithLinkDemands")]
        public static string GetMimeFromFileByte(byte[] fileByte)
        {
            return "image/jpeg";

            byte[] buffer = new byte[256];
            using (var fs = new MemoryStream(fileByte))
            {
                if (fs.Length >= 256)
                    fs.Read(buffer, 0, 256);
                else
                    fs.Read(buffer, 0, (int)fs.Length);
            }
            try
            {
                UInt32 mimetype;
                FindMimeFromData(0, null, buffer, 256, null, 0, out mimetype, 0);
                IntPtr mimeTypePtr = new IntPtr(mimetype);
                string mime = Marshal.PtrToStringUni(mimeTypePtr);
                Marshal.FreeCoTaskMem(mimeTypePtr);

                return mime;
            }
            catch (System.AccessViolationException ex)
            {
                return "image/jpeg";
            }
            catch (System.Exception ex)
            {
                return "image/jpeg";
            }
        }

        public static string ConvertImageToBase64String(byte[] fileByte)
        {
            if (fileByte != null && fileByte.Length > 0)
            {
                string mimeType = GetMimeFromFileByte(fileByte);
                string base64Image = Convert.ToBase64String(fileByte);
                if (!string.IsNullOrEmpty(mimeType) && (mimeType.Contains("image")))
                {
                    return string.Format("data:{0};base64,{1}", mimeType, base64Image);
                }
                else
                {
                    return base64Image;
                }
            }

            return null;
        }

        public static byte[] ConvertImageBase64StringToByte(string base64Image)
        {
            if (!string.IsNullOrEmpty(base64Image))
            {
                string[] arrThumb = base64Image.Split(new string[] { "base64," }, StringSplitOptions.RemoveEmptyEntries);
                if (arrThumb.Length == 1)
                {
                    return Convert.FromBase64String(arrThumb[0]);
                }

                return Convert.FromBase64String(arrThumb[1]);
            }

            return null;
        }
    }
}
