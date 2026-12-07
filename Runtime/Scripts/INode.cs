/*
 * Copyright (c) 2026 Kokowolo. All Rights Reserved. 
 * Author(s): Kokowolo, Will Lacey
 * Date Created: December 19, 2024
 * 
 * Additional Comments:
 *		File Line Length: ~140
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kokowolo.Pathfinding
{
    public interface INode
    {
        /// <summary>
        /// Can this node be explored (this is essentially visited if no fog of war)?
        /// </summary>
        public bool IsExplorable { get; set; }

        /// <summary>
        /// Can this node be visited currently?
        /// </summary>
        public bool IsVisitable { get; set; }

        /// <summary>
        /// (G cost) Property used for tracking a node's distance from a source node.
        /// </summary>
        public int Distance { get; set; }

        /// <summary>
        /// (H Cost) Reference to a node's optimal/potential distance from a source node; this value can be used to gauge the possible 
        /// distance this node is from the source node and will return the lowest potential distance cost.
        /// </summary>
        public int SearchHeuristic { get; set; }

        /// <summary>
        /// (F Cost) Reference to a node's distance priority for when it should be evaluated in the search relative to other nodes; this 
        /// value is determined by a node's current distance from the source node and the search heuristic.
        /// </summary>
        public static int GetSearchPriority(INode iNode) => iNode.Distance + iNode.SearchHeuristic;

        /// <summary>
        /// A reference tracker to a node's previous neighbor that updated this node's distance from a source node; this value can be 
        /// recursively used to trace the path from a node to the starting source node.
        /// </summary>
        public INode PathFrom { get; set; }

        /// <summary>
        /// A reference to a node's adjacent neighbor in the linked list data structure of the PathfindingNodePriorityQueue object; if this 
        /// property is null, then the cell has no neighbor in the queue.
        /// </summary>
        public INode NextWithSamePriority { get; set; }

        /// <summary>
        /// Tracker of which phase of the search a node is in, relative to <see cref="AStarPathfinding.SearchFrontierPhase"/>; either not 
        /// yet in the frontier (less than), currently part of the frontier (equal to), or behind the frontier (greater than).
        /// </summary>
        public int SearchPhase { get; set; }
    }

    public static class INodeExtensions
    {
        /// <summary>
        /// (F Cost) Reference to a node's distance priority for when it should be evaluated in the search relative to other nodes; this 
        /// value is determined by a node's current distance from the source node and the search heuristic.
        /// </summary>
        public static int GetSearchPriority(this INode iNode)
        {
            return iNode.Distance + iNode.SearchHeuristic;
        }

        public static bool IsReached(this INode iNode)
        {
            return iNode.SearchPhase >= AStarPathfinding.SearchFrontierPhase; // includes frontier nodes, whose distance may not be final
        }

        public static bool IsSearched(this INode iNode)
        {
            return iNode.SearchPhase > AStarPathfinding.SearchFrontierPhase; // exists in AStarPathfinding.SearchedNodes
        }
    }
}