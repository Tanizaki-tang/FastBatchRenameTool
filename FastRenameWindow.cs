using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class FastRenameWindow : EditorWindow
{
    [SerializeField]
    private VisualTreeAsset m_VisualTreeAsset = default;
    
    [MenuItem("Window/UI Toolkit/FastRenameWindow")]
    public static void ShowExample()
    {
        FastRenameWindow wnd = GetWindow<FastRenameWindow>();
        wnd.titleContent = new GUIContent("FastRenameWindow");
    }

    [MenuItem("GameObject/FastRename", true)]
    private static bool chooseObj()
    {
        if (Selection.objects.Length == 0)
        {
            return false;
        }
        return true;
    }

    [MenuItem("GameObject/FastRename",false,0)]
    private static void OpenRenameToolFromContextMenu()
    {
        GetWindow<FastRenameWindow>("Fast Rename GameObjects").Show();
    }
    public void CreateGUI()
    {
        VisualElement root = rootVisualElement;
        
        // Check if m_VisualTreeAsset is not null before using it
        if (m_VisualTreeAsset == null)
        {
            Debug.LogError("需要手动配置m_VisualTreeAsset");
            return;
        }
        
        // Instantiate UXML
        VisualElement labelFromUXML = m_VisualTreeAsset.Instantiate();
        root.Add(labelFromUXML);

        var batchNameText = labelFromUXML.Q<TextField>("RenameFiled");
        if (batchNameText == null)
        {
            Debug.LogError("获取RenameFiled失败");
            return;
        }
        
        var startNumberText = labelFromUXML.Q<TextField>("Number");
        int startNumber = 0;
        

        var comfirmButton = labelFromUXML.Q<Button>("Rename");
        
        if(comfirmButton == null)
        {
            Debug.Log("确认按钮为空");
            return;
        }
        else
        {
            comfirmButton.clicked += () =>
            {
                string batchName = batchNameText.text;
                if(batchName == "")
                {
                    Debug.Log("未输入有效文件名");
                    return;
                }
                try
                {
                    startNumber = int.Parse(startNumberText.text);
                }
                catch (FormatException)
                {
                    Debug.Log("输入格式错误，无法转换为数字");
                    return;
                }
                catch
                {
                    Debug.Log("捕获到其他输入错误，转换数字失败");
                    return;
                }
                Rename(batchName,startNumber);
            };
        }
        
    }

    public void Rename(string name,int startIdx)
    {
        name = name.Trim();
        int idx = startIdx;
        bool isAsset = false;
        foreach(var obj in Selection.objects)
        {
            isAsset = false;
            //判断是场景物品还是资产物品。方法：场景物品无后缀
            string objPath =AssetDatabase.GetAssetPath(obj);
            if(Path.GetExtension(objPath)!="")
            {
                //Unity资产默认以m_开头，在显示时自动优化掉m_，所以要检查用户是否也用了这个开头
                if(name.Length > 2 && name.Substring(0,2)!="m_")
                {
                    string tmp =name.Remove(0, 1);
                    name= tmp.Insert(0, "M");
                }
                isAsset = true;
            }
            obj.name = name + idx.ToString();
            idx++;

            //如果是资产物品，还需要手动保存
            if(isAsset)
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
        }
    }
}
