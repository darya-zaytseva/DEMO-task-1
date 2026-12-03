using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComfortProducts
{
    public static class Models
    {
        // Элемент выпадающего списка (тип продукции, материал)
        public class LookupItem
        {
            public int Id { get; set; }
            public string Title { get; set; }

            public override string ToString()
            {
                return Title;
            }
        }

        // Продукт для формы редактирования
        public class Product
        {
            public int Id { get; set; }
            public string Article { get; set; }
            public string Title { get; set; }
            public int ProductTypeId { get; set; }
            public int MaterialTypeId { get; set; }
            public decimal MinPartnerCost { get; set; }
        }

        // Продукт для карточки в списке
        public class ProductListItem
        {
            public int Id { get; set; }
            public string TypeTitle { get; set; }
            public string Title { get; set; }
            public string Article { get; set; }
            public decimal MinPartnerCost { get; set; }
            public string MaterialTitle { get; set; }
            public int ProductionHours { get; set; }
        }

        // Строка таблицы цехов
        public class WorkshopListItem
        {
            public string WorkshopTitle { get; set; }
            public int WorkerCount { get; set; }
            public double ProductionTime { get; set; }
        }
    }
}
