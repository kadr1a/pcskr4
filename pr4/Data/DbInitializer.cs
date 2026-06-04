using TouristGuide.Models;

namespace TouristGuide.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        if (context.Cities.Any())
        {
            return;
        }

        var cities = new List<City>
        {
            new()
            {
                Name = "Москва",
                Region = "Центральный федеральный округ",
                Population = 13_010_000,
                ShortDescription = "Столица России, крупнейший экономический и культурный центр.",
                History = "Первое письменное упоминание Москвы относится к 1147 году. Город стал центром объединения русских земель и с XVI века — столицей государства.",
                CoatOfArmsDescription = "Герб: всадник с копьём на красном поле (святой Георгий Победоносец).",
                ImageUrl = "/images/moscow.svg",
                Attractions =
                [
                    new Attraction
                    {
                        Name = "Красная площадь",
                        ShortDescription = "Главная площадь страны и объект Всемирного наследия ЮНЕСКО.",
                        History = "Площадь сформировалась в конце XV века. На ней находятся Кремль, Собор Василия Блаженного и Мавзолей.",
                        ImageUrl = "/images/red-square.svg",
                        WorkingHours = "Круглосуточно (отдельные объекты — по расписанию музеев)",
                        VisitCost = 0
                    },
                    new Attraction
                    {
                        Name = "Московский Кремль",
                        ShortDescription = "Историко-архитектурный комплекс в центре Москвы.",
                        History = "Крепость с XI века, резиденция русских государей и президентов России.",
                        ImageUrl = "/images/kremlin.svg",
                        WorkingHours = "10:00–17:00, выходной — четверг",
                        VisitCost = 700
                    }
                ]
            },
            new()
            {
                Name = "Санкт-Петербург",
                Region = "Северо-Западный федеральный округ",
                Population = 5_600_000,
                ShortDescription = "Культурная столица России на берегах Невы.",
                History = "Основан Петром I в 1703 году как морские ворота империи. Архитектура города сформирована в XVIII–XIX веках.",
                CoatOfArmsDescription = "Герб: два перекрещённых якоря на красном поле.",
                ImageUrl = "/images/spb.svg",
                Attractions =
                [
                    new Attraction
                    {
                        Name = "Эрмитаж",
                        ShortDescription = "Один из крупнейших художественных музеев мира.",
                        History = "Коллекция началась с приобретений Екатерины II. Музей открыт для публики с 1852 года.",
                        ImageUrl = "/images/hermitage.svg",
                        WorkingHours = "10:30–18:00, выходной — понедельник",
                        VisitCost = 500
                    },
                    new Attraction
                    {
                        Name = "Петропавловская крепость",
                        ShortDescription = "Место основания Санкт-Петербурга.",
                        History = "Заложена 27 мая 1703 года. В соборе похоронены российские императоры.",
                        ImageUrl = "/images/peter-fortress.svg",
                        WorkingHours = "09:30–20:00",
                        VisitCost = 450
                    }
                ]
            },
            new()
            {
                Name = "Казань",
                Region = "Приволжский федеральный округ",
                Population = 1_300_000,
                ShortDescription = "Столица Татарстана, город на слиянии Волги и Казанки.",
                History = "Основан более тысячи лет назад. Сочетает татарскую и русскую культурные традиции.",
                CoatOfArmsDescription = "Герб: змея под короной и под крылом летящего дракона.",
                ImageUrl = "/images/kazan.svg",
                Attractions =
                [
                    new Attraction
                    {
                        Name = "Казанский Кремль",
                        ShortDescription = "Объект Всемирного наследия ЮНЕСКО на берегу Казанки.",
                        History = "Комплекс включает мечеть Кул-Шариф, Благовещенский собор и башню Сююмбике.",
                        ImageUrl = "/images/kazan-kremlin.svg",
                        WorkingHours = "08:00–22:00",
                        VisitCost = 0
                    }
                ]
            }
        };

        context.Cities.AddRange(cities);
        context.SaveChanges();
    }
}
