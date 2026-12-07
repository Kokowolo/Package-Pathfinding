/*
 * Copyright (c) 2026 Kokowolo. All Rights Reserved. 
 * Author(s): Kokowolo, Will Lacey
 * Date Created: August 22, 2022
 * 
 * Additional Comments:
 *		File Line Length: ~140
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

using Kokowolo.Utilities;

namespace Kokowolo.Pathfinding
{
    public class DebugNodeObject : MonoBehaviour, IPoolableMonoBehaviour
    {
        /*██████████████████████████████████████████████████████████*/
        #region Fields

        [SerializeField] TextMeshProUGUI titleText;
        [SerializeField] TextMeshProUGUI subtitleText;
        [SerializeField] TextMeshProUGUI gCostText;
        [SerializeField] TextMeshProUGUI hCostText;
        [SerializeField] TextMeshProUGUI fCostText;
        [SerializeField] Image background; // optional

        #endregion
        /*██████████████████████████████████████████████████████████*/
        #region Properties

        public INode INode { get; private set; }

        public static Color ColorIsNotExplorable = new Color(1, 0, 0, 0.25f); // red
        public static Color ColorSearchFrontier = new Color(0, 1, 0, 0.7f); // green
        public static Color ColorBehindSearchFrontier = new Color(1f, 0.92f, 0.016f, 0.7f); // yellow
        public static Color ColorUnsearched = new Color(1, 1, 1, 0.25f); // white
        public static float BackgroundAlpha = 0.2f;

        #endregion
        /*██████████████████████████████████████████████████████████*/
        #region Functions

        public void Initialize(INode iNode, string title, string subtitle,  float scale) 
        {
            INode = iNode;

            name = $"DebugNode {title} ({subtitle})";
            titleText.text = title;
            subtitleText.text = subtitle;
            transform.localScale *= scale;
        }

        /// <summary>
        /// Refreshes to INode's current search values
        /// </summary>
        public void Refresh(Vector3 position, Quaternion rotation, int searchFrontierPhase)
        {
            Refresh(position, rotation, searchFrontierPhase, INode.SearchPhase, INode.Distance, INode.SearchHeuristic);
        }

        /// <summary>
        /// Refreshes to the given search values rather than INode's current ones, i.e. to show how INode was earlier in a search
        /// </summary>
        public void Refresh(Vector3 position, Quaternion rotation, int searchFrontierPhase, int searchPhase, int distance, int searchHeuristic)
        {
            transform.SetPositionAndRotation(position, rotation);
            gameObject.SetActive(INode.IsExplorable);

            SetTextColor(GetPathfindingColor(searchFrontierPhase, searchPhase));

            if (searchPhase < searchFrontierPhase)
            {
                gCostText.text = "";
                hCostText.text = "";
                fCostText.text = "";
            }
            else
            {
                gCostText.text = "G:" + distance.ToString();
                hCostText.text = "H:" + searchHeuristic.ToString();
                fCostText.text = "F:" + (distance + searchHeuristic).ToString();
            }
        }

        public void SetTitleTextColor(Color color)
        {
            titleText.color = color;
            subtitleText.color = color;
        }

        void SetTextColor(Color color)
        {
            titleText.color = color;
            subtitleText.color = color;
            gCostText.color = color;
            hCostText.color = color;
            fCostText.color = color;
            if (background) background.color = color.WithAlpha(BackgroundAlpha);
        }

        Color GetPathfindingColor(int searchFrontierPhase, int searchPhase)
        {
            if (!INode.IsExplorable || !INode.IsVisitable)
            {
                return ColorIsNotExplorable;
            }
            else if (searchPhase == searchFrontierPhase)
            {
                return ColorSearchFrontier;
            }
            else if (searchPhase > searchFrontierPhase)
            {
                return ColorBehindSearchFrontier;
            }
            else // !INode.IsReached
            {
                return ColorUnsearched;
            }
        }

        void IPoolable.OnAddedToPool()
        {
            gameObject.SetActive(false);
        }

        #endregion
        /*██████████████████████████████████████████████████████████*/
    }
}