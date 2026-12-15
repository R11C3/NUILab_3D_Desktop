
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class AgentActionController : MonoBehaviour
{
    public AgentKnowledge knowledge;
    public AgentUI agentUI;
    public ExperimentManager experimentManager;
    private List<AIHighlight> activeHighlights = new();

    public void PerformAction(
        AgentAction action,
        string message = "")
    {
        if(experimentManager.State != ExperimentState.Running)
            return;
        switch (action)
        {
            case AgentAction.HighlightTarget:
                HighlightPath(knowledge.FindFilePath(experimentManager.CurrentTask.targetId));
                break;

            case AgentAction.SuggestNavigation:
                ShowTaskTarget(experimentManager.CurrentTask.targetId, message);
                break;

            case AgentAction.CelebrateCompletion:
                agentUI.DisplayResponse(
                    message +
                    "I'm ready for the next task."
                );
                break;
        }
    }

    public void ShowTaskTarget(string targetFileName, string message)
    {
        string fullPath = knowledge.FindFilePath(targetFileName);

        if (string.IsNullOrEmpty(fullPath))
        {
            agentUI.DisplayResponse(
                "I couldn't locate the target file."
            );

            return;
        }

        string displayPath = knowledge.GetDisplayPath(fullPath);

        agentUI.DisplayResponse(
            message + "\n\n" + displayPath
        );

        HighlightTarget(targetFileName);
    }

    private void HighlightPath(string path)
    {
        ClearHighlight();
        List<String> targets = BuildTargetPath(path);
        foreach(String target in targets)
        {
            HighlightTarget(target);
        }
    }

    private void HighlightTarget(string fileId)
    {
        // Find the target cube in the scene.
        T_Application[] cubes =
            FindObjectsByType<T_Application>();

        foreach (T_Application cube in cubes)
        {
            // Debug.Log(cube.fileName + " : " + fileId);
            if (cube.fileName.Contains(fileId))
            {
                Debug.Log("Highlighting target: " + fileId);
                AIHighlight target = cube.GetComponentInChildren<AIHighlight>();
                target.SetGlow(true);
                activeHighlights.Add(target);

                break;
            }
        }
    }

    private void ClearHighlight()
    {
        AIHighlight[] highlights = FindObjectsByType<AIHighlight>();
        foreach(AIHighlight obj in highlights)
        {
            obj.SetGlow(false);
        }

        activeHighlights.Clear();
    }

    public List<string> BuildTargetPath(string fullFilePath)
    {
        List<string> targetPath = new List<string>();

        string rootPath = Path.GetFullPath(
            Path.Combine(Application.persistentDataPath, "TEST_DIRECTORY")
        );

        string targetFullPath = Path.GetFullPath(fullFilePath);

        // Generate a path relative to TEST_DIRECTORY.
        string relativePath = Path.GetRelativePath(
            rootPath,
            targetFullPath
        );

        // Make sure the target is inside the root directory.
        if (relativePath == ".." ||
            relativePath.StartsWith(".." + Path.DirectorySeparatorChar) ||
            Path.IsPathRooted(relativePath))
        {
            Debug.LogError("Target is outside TEST_DIRECTORY!");
            return targetPath;
        }

        // Split the filepath into individual folder/file names.
        string[] segments = relativePath.Split(
            new char[] { '/', '\\' },
            System.StringSplitOptions.RemoveEmptyEntries
        );

        foreach (string segment in segments)
        {
            targetPath.Add(segment);
        }

        return targetPath;
    }
}
