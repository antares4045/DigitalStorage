using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using RimWorld;
using System;

namespace DigitalStorage
{
    public class ITab_DigitalStorage : ITab
    {
        private Vector2 scrollPosition;
        private const float RowHeight = 28f;

        public ITab_DigitalStorage()
        {
            size = new Vector2(420f, 480f);
            labelKey = "DigitalStorageContents";
        }

        protected override void FillTab()
        {
            var storage = (Building_DigitalStorage)SelThing;

            Rect rect = new Rect(0f, 0f, size.x, size.y).ContractedBy(10f);

            Widgets.Label(new Rect(rect.x, rect.y, rect.width, 30f),
                $"Stored items: {storage.TotalCount}");

            Rect outRect = new Rect(rect.x, rect.y + 35f, rect.width, rect.height - 35f);
            Rect viewRect = new Rect(0f, 0f, rect.width - 16f,
                storage.StoredItems.Count * RowHeight);

            Widgets.BeginScrollView(outRect, ref scrollPosition, viewRect);

            float curY = 0f;

            foreach (var item in storage.StoredItems)
            {
                DrawRow(new Rect(0f, curY, viewRect.width, RowHeight), storage, item);
                curY += RowHeight;
            }

            Widgets.EndScrollView();
        }

        private void DrawRow(Rect rect, Building_DigitalStorage storage, StoredItem item)
        {
            Widgets.DrawHighlightIfMouseover(rect);

            Rect iconRect = new Rect(rect.x, rect.y, 24f, 24f);
            Widgets.ThingIcon(iconRect, item.def);

            Rect labelRect = new Rect(rect.x + 30f, rect.y,
                rect.width - 120f, rect.height);

            string label = $"{item.def.LabelCap} x{item.count}";

            if (item.hasQuality)
                label += $" ({item.quality})";

            Widgets.Label(labelRect, label);

            Rect buttonRect1 = new Rect(rect.x + rect.width - 240f,
                rect.y + 2f, 70f, 24f);

            Rect buttonRect2 = new Rect(rect.x + rect.width - 160f,
                rect.y + 2f, 70f, 24f);
            
            Rect buttonRect3 = new Rect(rect.x + rect.width - 80f,
                rect.y + 2f, 70f, 24f);

            if (Widgets.ButtonText(buttonRect1, "Take"))
            {
                storage.SpawnStoredItem(item, 1, true, true);
            }

            if (Widgets.ButtonText(buttonRect2, "TakeStack"))
            {
                storage.SpawnStoredItem(item, item.def.stackLimit, true, true);
            }

            if (Widgets.ButtonText(buttonRect3, "TakeAll"))
            {
                // int cnt = (int)Math.Ceiling((double)item.count / (double)item.def.stackLimit);
                // for(int i=0;i<cnt;i++)
                //     storage.SpawnStoredItem(item, item.def.stackLimit, true, true);
                storage.SpawnStoredItem(item, item.count, true, true);
            }

        }
    }
}