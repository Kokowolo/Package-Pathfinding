/*
 * Copyright (c) 2026 Kokowolo. All Rights Reserved. 
 * Author(s): Kokowolo, Will Lacey
 * Date Created: October 12, 2020
 * 
 * Additional Comments:
 *      The original version of this file can be found here: https://catlikecoding.com/unity/tutorials/hex-map/ within Catlike Coding's 
 *      tutorial series: Hex Map; this file has been updated to better fit this project
 *
 *		File Line Length: ~140
 */


using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Kokowolo.Utilities;

namespace Kokowolo.Pathfinding
{
    public static class AStarPathfinding
    {
        /*██████████████████████████████████████████████████████████*/
        #region Events

        public static event Action OnStartSearch;
        // public static event Action OnStopSearch;
        public static event Action<OnNodeUpdatedEventArgs> OnNodeUpdated;
        public class OnNodeUpdatedEventArgs
        {
            public INode iNode;
        }

        #endregion
        /*██████████████████████████████████████████████████████████*/
        #region Fields

        static NodePriorityQueue searchFrontier;
        
        static List<INode> searchedNodes = new List<INode>();

        static OnNodeUpdatedEventArgs args = new OnNodeUpdatedEventArgs();

        #endregion
        /*██████████████████████████████████████████████████████████*/
        #region Properties

        public static int SearchFrontierPhase { get; private set; }
        public static NodePath SearchPath = new NodePath();

        #endregion
        /*██████████████████████████████████████████████████████████*/
        #region Functions

        /// <summary>
        /// Tries to extend path by one step onto target. This never searches and never changes a node's search data (i.e. PathFrom), so a
        /// prior search stays usable. If false, path is returned unaltered.
        /// <para>
        /// If target is the node before path's end, then path steps back (its end is removed) unless canCreatePathsWithRepeatNodes, in
        /// which case target is added again so that path goes back and forth (i.e. A -> B -> A).
        /// </para>
        /// </summary>
        public static bool TryAddNodeToPath(IPathfinder pathfinder, INode target, NodePath path,
            int maxDistance = int.MaxValue, bool canCreatePathsWithRepeatNodes = false)
        {
            if (target == null || !path.IsValid) return false;

            INode end = path.End;
            if (target == end) return true; // path already ends on target

            if (!canCreatePathsWithRepeatNodes)
            {
                // step back onto the previous node
                if (target == path.Penultimate)
                {
                    path.RemoveAt(path.Length - 1);
                    return true;
                }

                if (path.Contains(target)) return false;
            }

            // NOTE: the pathfinder decides whether end to target is a legal step, which includes whether the two are within reach
            if (!pathfinder.IsValidMove(end, target)) return false;

            // make sure path won't get too long; path.Distance is used since path may have taken a longer route than the search did
            int moveCost = pathfinder.GetMoveCost(end, target);
            if (path.Distance + moveCost > maxDistance) return false;

            path.Add(target, moveCost);
            return true;
        }

        // public static bool TryReduceOutsideMovementRangePath(IPathfinder pathfinder, NodePath path)
        // {
        //     bool hasReduced = false;
        //     while (path.IsValid && pathfinder.IsPathOutsideMovementRange(path))
        //     {
        //         path.RemoveAt(path.Length - 1);
        //         hasReduced = true;
        //     }
        //     return hasReduced;
        // }

        public static NodePath Search(IPathfinder pathfinder, INode start, INode end, int maxDistance = int.MaxValue)
        {
            OnStartSearch?.Invoke();

            SearchFrontierPhase += 2; // initialize new search frontier phase

            // initialize the search priority queue and searched nodes list
            if (searchFrontier == null) searchFrontier = new NodePriorityQueue();
            else searchFrontier.Clear();
            searchedNodes.Clear();

            // add the starting node to the queue
            UpdateNode(iNode: start, searchPhase: SearchFrontierPhase, distance: 0, pathFrom: null);
            searchFrontier.Enqueue(start);

            // as long as there is something in the queue, keep searching
            while (searchFrontier.Count > 0)
            {
                // pop current node 
                INode current = searchFrontier.Dequeue();
                UpdateNode(current, current.SearchPhase + 1, current.Distance, current.PathFrom);
                searchedNodes.Add(current);

                // check if we've found the target node
                if (current == end) 
                {
                    TryGetPreexistingPath(start, end, SearchPath);
                    return SearchPath;
                }

                foreach (INode neighbor in pathfinder.GetNeighborsFrom(current))
                {
                    // check if the neighbors are valid nodes to search; invalid if already out of the queue or if not valid move
                    if (neighbor.SearchPhase > SearchFrontierPhase || !pathfinder.IsValidMove(current, neighbor)) continue;
                    
                    // if they are valid, calculate distance and add them to the queue
                    int moveCost = pathfinder.GetMoveCost(current, neighbor);

                    // distance is calculated from move cost
                    int distance = current.Distance + moveCost;

                    // adding a new node that hasn't been updated
                    if (neighbor.SearchPhase < SearchFrontierPhase)
                    {
                        if (distance <= maxDistance)
                        {
                            UpdateNode(iNode: neighbor, searchPhase: SearchFrontierPhase, distance, pathFrom: current);
                            
                            // 3.3 Admissible Heuristic https://catlikecoding.com/unity/tutorials/hex-map/part-16/
                            if (end == null) neighbor.SearchHeuristic = 0; // searches everything
                            else neighbor.SearchHeuristic = pathfinder.GetHeuristicCost(neighbor, end);
                            
                            searchFrontier.Enqueue(neighbor);
                        }
                    }
                    else if (distance < neighbor.Distance) // adjusting node that's already in queue
                    {
                        int oldPriority = INode.GetSearchPriority(neighbor);
                        UpdateNode(iNode: neighbor, neighbor.SearchPhase, distance, pathFrom: current);
                        searchFrontier.Change(neighbor, oldPriority);
                    }
                }
            }
            SearchPath.Clear(); // TODO: break when found and clear this at the beginning
            return SearchPath;
        }

        public static List<INode> SearchAllFrom(IPathfinder pathfinder, INode start, int maxDistance = int.MaxValue)
        {
            Search(pathfinder, start, null, maxDistance);
            return searchedNodes;
        }

        static void UpdateNode(INode iNode, int searchPhase, int distance, INode pathFrom)
        {
            iNode.SearchPhase = searchPhase;
            iNode.Distance = distance;
            // node.MoveCost = pathFrom != null ? distance - pathFrom.Distance : distance;
            iNode.PathFrom = pathFrom;

            args.iNode = iNode;
            OnNodeUpdated?.Invoke(args);
        }

        /// <summary>
        /// Gets the path after <see cref="SearchAllFrom"/> was called to avoid having to search again. Notably it may not be able to find a
        /// path in which path is returned unaltered.
        /// </summary>
        public static bool TryGetPreexistingPath(INode start, INode end, NodePath path)
        {
            if (start == null || end == null) return false;
            if (start == end || end.SearchPhase < start.SearchPhase) return false;
            List<INode> p = ListPool.Get<INode>();
            INode curr;
            for (curr = end; curr != null && curr != start; curr = curr.PathFrom) 
            {
                p.Add(curr);
            }
            if (curr != null)
            {
                p.Add(start);
                p.Reverse();
                path.Copy(p);
            }
            ListPool.Release(ref p);
            return curr != null;
        }

        #endregion
        /*██████████████████████████████████████████████████████████*/
    }
}