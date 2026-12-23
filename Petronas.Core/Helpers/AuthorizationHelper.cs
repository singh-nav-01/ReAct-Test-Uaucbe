using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Petronas.Core.Helpers
{
    public class AuthorizationHelper
    {
        /// <summary>
        /// Using for check access right
        /// </summary>
        /// <param name="accessRights"></param>
        /// <param name="accessBit"></param>
        /// <returns></returns>
        public static bool CheckAccessRights(byte[] accessRights, byte[] accessBit)
        {
            var accessRightsFull = new byte[255];
            var accessBitFull = new byte[255];
            var result = new byte[255];

            Array.Copy(accessRights, 0, accessRightsFull, accessRightsFull.Length - accessRights.Length, accessRights.Length);
            Array.Copy(accessBit, 0, accessBitFull, accessBitFull.Length - accessBit.Length, accessBit.Length);

            for (int x = 0; x < result.Length; x++)
            {
                result[x] = (byte)(accessRightsFull[x] & accessBitFull[x]);
                if (result[x] != accessBitFull[x])
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Using for add access rights
        /// </summary>
        /// <param name="accessRights"></param>
        /// <param name="accessBit"></param>
        /// <returns></returns>
        public static byte[] AddAccessRights(byte[] accessRights, byte[] accessBit)
        {
            var accessRightsFull = new byte[255];
            var accessBitFull = new byte[255];
            var result = new byte[255];

            Array.Copy(accessRights, 0, accessRightsFull, accessRightsFull.Length - accessRights.Length, accessRights.Length);
            Array.Copy(accessBit, 0, accessBitFull, accessBitFull.Length - accessBit.Length, accessBit.Length);

            for (int x = 0; x < result.Length; x++)
            {
                result[x] = (byte)(accessRightsFull[x] | accessBitFull[x]);
            }

            return result;
        }

        public static bool IsHasRight(string rights, List<string> currentUserAccessRights)
        {
            var listRight = rights.Split(',');

            bool intersect = listRight.Any(p => currentUserAccessRights.Any(p.Contains));
            return intersect;
        }

        public static byte[] HexToByteArray(String hexString)
        {
            hexString = hexString.Trim();

            int numberChars = hexString.Length;

            if (hexString.Contains("0x"))
            {
                hexString = hexString.Substring(2, numberChars - 2);
                numberChars -= 2;
            }

            if (numberChars % 2 > 0)
            {
                hexString = "0" + hexString;
                numberChars += 1;
            }

            byte[] bytes = new byte[numberChars / 2];

            for (int i = 0; i < numberChars; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hexString.Substring(i, 2), 16);
            }

            return bytes;
        }

        public static byte[] ToByteArray(object data)
        {
            return (byte[])data;
        }

        public static string ToHexString(byte[] data, bool showPrefix)
        {
            string hexString;

            if (data == null)
                hexString = "0";
            else
                hexString = BitConverter.ToString(data).Replace("-", "");

            if (showPrefix)
                hexString = "0x" + hexString;

            return hexString;
        }

        public static  byte[] IntToByArray(int intNum)
        {
            string hexNum = intNum.ToString("X");  // Gives you hexadecimal
            return HexToByteArray(hexNum);
        }

        public static int ToInteger(object data, int defaultValue = -1)
        {
            if (data == DBNull.Value)
            {
                return defaultValue;
            }
            else if (data == null)
            {
                return defaultValue;
            }
            else
            {
                Regex pattern = new Regex(@"^[-+]?([\d]+[.]?(\d)*|[\d]*[.]?(\d)+)$");

                if (pattern.IsMatch(data.ToString().Replace(",", "")))
                {
                    return Convert.ToInt32(ToDecimal(data));
                }
                else
                {
                    return defaultValue;
                }
            }
        }

        public static decimal ToDecimal(object data)
        {
            return ToDecimal(data, 0);
        }

        public static decimal ToDecimal(object data, decimal defaultValue)
        {
            if (data == DBNull.Value)
            {
                return defaultValue;
            }
            else if (data == null)
            {
                return defaultValue;
            }
            else
            {
                Regex pattern = new Regex(@"^[-+]?([\d]+[.]?(\d)*|[\d]*[.]?(\d)+)$");

                if (pattern.IsMatch(data.ToString().Replace(",", "")))
                {
                    return Convert.ToDecimal(data.ToString().Replace(",", ""));
                }
                else
                {
                    return defaultValue;
                }
            }
        }
    }
}
