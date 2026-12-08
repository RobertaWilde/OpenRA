#region Copyright & License Information
/*
 * Copyright (c) The OpenRA Developers and Contributors
 * This file is part of OpenRA, which is free software. It is made
 * available to you under the terms of the GNU General Public License
 * as published by the Free Software Foundation, either version 3 of
 * the License, or (at your option) any later version. For more
 * information, see COPYING.
 */
#endregion

using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OpenRA.Mods.Common.Traits;
using OpenRA.Primitives;
using OpenRA.Support;

namespace OpenRA.Test
{
	[TestFixture]
	sealed class ColorPickerManagerTest
	{
		readonly ColorPickerManagerInfo colorPicker = new();
		readonly MersenneTwister random = new(1234);

		[TestCase(2)]
		[TestCase(4)]
		[TestCase(8)]
		[TestCase(16)]
		[TestCase(32)]
		[TestCase(64)]
		public void AssignedColorsAreDistinct(int playerCount)
		{
			var assigned = AssignColors(playerCount, []);

			AssertColorsAreDistinct(assigned);
		}

		[Test]
		public void AssignedColorsRemainDistinctFromTerrain()
		{
			var terrainColors = new[]
			{
				Color.FromArgb(0x39, 0x1D, 0x1D),
				Color.FromArgb(0x98, 0x33, 0x1F),
				Color.FromArgb(0xF5, 0x76, 0x06),
				Color.FromArgb(0xF5, 0x06, 0x06),
				Color.FromArgb(0xDD, 0xB8, 0xFF),
				Color.FromArgb(0xAC, 0xF2, 0x18),
				Color.FromArgb(0x06, 0xF7, 0x39),
				Color.FromArgb(0xF2, 0xBC, 0x18),
				Color.FromArgb(0x20, 0x07, 0x38),
				Color.FromArgb(0x28, 0x0D, 0xF6),
				Color.FromArgb(0x79, 0xF2, 0xAA),
				Color.FromArgb(0x34, 0xBA, 0x93),
				Color.FromArgb(0xF8, 0x61, 0xA4),
				Color.FromArgb(0xC7, 0x18, 0xF2),
				Color.FromArgb(0x79, 0xCE, 0xF2),
				Color.FromArgb(0x2F, 0x86, 0xF2)
			};

			var assigned = AssignColors(24, terrainColors);

			AssertColorsAreDistinct(assigned);

			foreach (var color in assigned)
				Assert.That(colorPicker.IsInvalidColor(color, terrainColors), Is.False,
					$"Color {color} is too similar to terrain.");
		}

		[Test]
		public void AddingPlayersDoesNotChangeExistingColors()
		{
			var assigned = AssignColors(8, []);
			var previous = assigned.ToArray();

			var preferred = Color.FromAhsv(0.42f, 0.95f, 0.95f);
			var colorPickerInfo = (IColorPickerManagerInfo)colorPicker;
			var color = colorPickerInfo.MakeValid(preferred, random, [], assigned);

			Assert.That(colorPicker.IsInvalidColor(color, assigned), Is.False);
			Assert.That(assigned, Is.EqualTo(previous));
		}

		[Test]
		public void RemovingAndAddingPlayersDoesNotChangeExistingColors()
		{
			var assigned = AssignColors(8, []);
			var remaining = assigned.Where((_, i) => i != 3).ToList();
			var previous = remaining.ToArray();

			var preferred = Color.FromAhsv(0f, 0.95f, 0.95f);
			var colorPickerInfo = (IColorPickerManagerInfo)colorPicker;
			var color = colorPickerInfo.MakeValid(preferred, random, [], remaining);

			Assert.That(colorPicker.IsInvalidColor(color, remaining), Is.False);
			Assert.That(remaining, Is.EqualTo(previous));
		}

		[Test]
		public void ValidPreferredColorIsPreserved()
		{
			var preferred = Color.FromAhsv(0.42f, 0.8f, 0.9f);
			var colorPickerInfo = (IColorPickerManagerInfo)colorPicker;

			Assert.That(colorPicker.IsInvalidColor(preferred, []), Is.False);
			Assert.That(colorPickerInfo.MakeValid(preferred, random, [], []), Is.EqualTo(preferred));
		}

		void AssertColorsAreDistinct(IReadOnlyList<Color> colors)
		{
			Assert.That(colors.Distinct().Count(), Is.EqualTo(colors.Count), "Colors must not be exact duplicates.");

			for (var i = 0; i < colors.Count; i++)
				for (var j = i + 1; j < colors.Count; j++)
					Assert.That(colorPicker.IsInvalidColor(colors[i], [colors[j]]), Is.False,
						$"Colors {colors[i]} and {colors[j]} are too similar.");
		}

		List<Color> AssignColors(int playerCount, IReadOnlyCollection<Color> terrainColors)
		{
			var assigned = new List<Color>();
			var colorPickerInfo = (IColorPickerManagerInfo)colorPicker;
			var preferred = Color.FromAhsv(0f, 0.95f, 0.95f);

			for (var i = 0; i < playerCount; i++)
			{
				var color = colorPickerInfo.MakeValid(preferred, random, terrainColors, assigned);
				assigned.Add(color);
			}

			return assigned;
		}
	}
}
