using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantHierarchy
{
	public static class GardenExtension
	{
		public static void WaterAll<T>(this Garden<T> garden, double amount) where T : Plant, IWaterable
		{
			foreach (var plant in garden.Plants)
				plant.Water(amount);
		}
	}
}