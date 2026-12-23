using Newtonsoft.Json;
using Petronas.Core.Common;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Caching;
using System.Web;
using System.Web.Hosting;

namespace Petronas.Domain.Helpers
{
    public class HierarchyHelper
    {
        public static DashboardTreeNodeViewModel TryGetOrganizationTree()
        {
            var result = MemoryCache.Default.Get(Constant.EnumerationName.OrganizationTree) as DashboardTreeNodeViewModel;
            if (result != null)
                return result;

            string organizationTreeFilePath = GetOrganizationTreeFilePath();
            if (File.Exists(organizationTreeFilePath))
            {
                var organizationTreeDataText = File.ReadAllText(organizationTreeFilePath);
                if (!string.IsNullOrEmpty(organizationTreeDataText))
                {
                    result = JsonConvert.DeserializeObject<DashboardTreeNodeViewModel>(organizationTreeDataText);
                    if (result != null)
                    {
                        CacheOrganizationTree(result);
                        return result;
                    }
                }
            }

            return result;
        }

        public static void StoreOrganizationTree(DashboardTreeNodeViewModel result)
        {
           try
            {
                var resultText = JsonConvert.SerializeObject(result);
                string organizationTreeFilePath = GetOrganizationTreeFilePath();

                var directory = Path.GetDirectoryName(organizationTreeFilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                File.WriteAllText(organizationTreeFilePath, resultText);
            }
            catch { }
        }

        public static void CacheOrganizationTree(DashboardTreeNodeViewModel result)
        {
            var policy = new CacheItemPolicy()
            {
                AbsoluteExpiration = DateTime.Now.AddHours(12)
            };
            var cacheItem = new CacheItem(Constant.EnumerationName.OrganizationTree, result);
            MemoryCache.Default.Set(cacheItem, policy);
        }

        public static void ClearOrganizationTree()
        {
            try
            {
                MemoryCache.Default.Remove(Constant.EnumerationName.OrganizationTree);
                string organizationTreeFilePath = GetOrganizationTreeFilePath();
                File.Delete(organizationTreeFilePath);
            }
            catch { }
        }

        private static string GetOrganizationTreeFilePath()
        {
            var homePath = Environment.GetEnvironmentVariable("HOME");
            if (!string.IsNullOrEmpty(homePath))
                return Path.Combine(homePath, "data", "OrganizationTreeData.json");

            string filePath = null;
            if (HttpContext.Current != null)
                filePath = HttpContext.Current.Server.MapPath("~/Logs/OrganizationTreeData.json");
            if (string.IsNullOrEmpty(filePath))
                filePath = HostingEnvironment.MapPath("~/Logs/OrganizationTreeData.json");

            return filePath;
        }

        public static DashboardTreeNodeViewModel FindCurrentSelectedNode(DashboardTreeNodeViewModel tree, Guid currentId)
        {
            DashboardTreeNodeViewModel result = null;
            if (tree.Id == currentId)
                return tree;

            foreach (var child in tree.Children)
            {
                result = FindCurrentSelectedNode(child, currentId);
                if (result != null)
                    break;
            }

            return result;
        }

        public static List<Guid> GetOpuLeafIds(DashboardTreeNodeViewModel node, bool isRoot = false)
        {
            var listLeafId = new List<Guid>();
            if (node.TypeName == Constant.EnterpriseType.OPU)
            {
                if (!isRoot)
                    listLeafId.Add(node.Id);
                return listLeafId;
            }

            foreach (var childNode in node.Children)
            {
                if (childNode.TypeName == Constant.EnterpriseType.OPU)
                {
                    listLeafId.Add(childNode.Id);
                }
                else
                {
                    var childNodeLeafIds = GetOpuLeafIds(childNode);
                    if (childNodeLeafIds.Any())
                        listLeafId.AddRange(childNodeLeafIds);
                }
            }

            return listLeafId;
        }

        public static List<Guid> GetLocationLeafIds(DashboardTreeNodeViewModel node)
        {
            var listLeafId = new List<Guid>();
            if (!node.Children.Any())
                return listLeafId;

            foreach (var childNode in node.Children)
            {
                listLeafId.Add(childNode.Id);
                if (childNode.Children.Any())
                {
                    var childNodeLeafIds = GetLocationLeafIds(childNode);
                    if (childNodeLeafIds.Any())
                        listLeafId.AddRange(childNodeLeafIds);
                }
            }

            return listLeafId;
        }

        private static List<DashboardTreeNodeViewModel> FindAllNodeTreeByType(DashboardTreeNodeViewModel node, string enterpriseType)
        {
            var result = new List<DashboardTreeNodeViewModel>();
            if (node.TypeName == enterpriseType)
                result.Add(node);

            if (!node.Children.Any())
                return result;

            foreach (var childNode in node.Children)
            {
                var childResults = FindAllNodeTreeByType(childNode, enterpriseType);
                if (childResults.Any())
                    result.AddRange(childResults);
            }

            return result;
        }
    }
}
