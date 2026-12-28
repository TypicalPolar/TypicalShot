/*
 * Greenshot - a free and open source screenshot tool
 * Copyright (C) 2007-2026 Thomas Braun, Jens Klingen, Robin Krom, Francis Noel
 * 
 * For more information see: https://getgreenshot.org/
 * The Greenshot project is hosted on GitHub https://github.com/greenshot/greenshot
 * 
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 * 
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 * 
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <https://www.gnu.org/licenses/>.
 */

using System;
using System.Collections.Generic;
using System.Linq;

namespace Greenshot.Plugin.T3Code.Api;

/// <summary>
/// The threads of all computers, and which computers are missing
/// </summary>
public sealed class T3TargetList
{
    /// <param name="targets">of each computer</param>
    /// <param name="problem">what the user should know, e.g. a computer which doesn't answer; null: nothing</param>
    public T3TargetList(IEnumerable<T3Target> targets, string problem = null)
    {
        // The projects with the latest activity first, whichever computer they are on. The order in a project stays
        Targets = targets.GroupBy(target => target.Project)
            .OrderByDescending(project => project.Max(target => target.LastActivity))
            .SelectMany(project => project)
            .ToList();
        Problem = string.IsNullOrEmpty(problem) ? null : problem;
    }

    public IReadOnlyList<T3Target> Targets { get; }
    public string Problem { get; }
}
