using ScheduleBot.Models;
using System.Text.Json;



public class JsonScheduleRepository : IScheduleRepository

{

    private readonly string _path;

    private readonly JsonSerializerOptions _opts = new()

    {

        PropertyNameCaseInsensitive = true,

        WriteIndented = true

    };



    public JsonScheduleRepository(string path)

    {

        _path = path;



        // Если файл отсутствует, создаем его с начальными данными (Seed Data)

        if (!File.Exists(_path))

        {

            var initialData = CreateInitialData();

            string json = JsonSerializer.Serialize(initialData, _opts);

            File.WriteAllText(_path, json);

        }

    }



    private ScheduleFile CreateInitialData()

    {

        return new ScheduleFile

        {

            Groups = new List<GroupSchedule>

            {

                // Группа 9А

                new GroupSchedule

                {

                    Group = "9A",

                    Days = new List<DaySchedule>

                    {

                        new DaySchedule { Day = "Monday", Lessons = new() { new Lesson("09:00", "Math", "Ivanov") } },

                        new DaySchedule { Day = "Tuesday", Lessons = new() { new Lesson("09:00", "Physics", "Petrova") } },

                        new DaySchedule { Day = "Wednesday", Lessons = new() },

                        new DaySchedule { Day = "Thursday", Lessons = new() },

                        new DaySchedule { Day = "Friday", Lessons = new() }

                    }

                },

                // Группа 11Б

                new GroupSchedule

                {

                    Group = "11Б",

                    Days = new List<DaySchedule>

                    {

                        new DaySchedule

                        {

                            Day = "Monday",

                            Lessons = new()

                            {

                                new Lesson("08:30", "Литература", "Толстая"),

                                new Lesson("10:15", "Физика (профиль)", "Эйнштейн")

                            }

                        },

                        new DaySchedule

                        {

                            Day = "Tuesday",

                            Lessons = new()

                            {

                                new Lesson("08:30", "Астрономия", "Галилей"),

                                new Lesson("10:15", "Обществознание", "Платон")

                            }

                        }

                    }

                },

                // Группа ИСП-21

                new GroupSchedule

                {

                    Group = "ИСП-21",

                    Days = new List<DaySchedule>

                    {

                        new DaySchedule

                        {

                            Day = "Monday",

                            Lessons = new()

                            {

                                new Lesson("10:00", "Разработка ПО", "Страуструп"),

                                new Lesson("11:40", "Архитектура ЭВМ", "Таненбаум")

                            }

                        },

                        new DaySchedule

                        {

                            Day = "Wednesday",

                            Lessons = new()

                            {

                                new Lesson("08:20", "Базы данных", "Дейт")

                            }

                        }

                    }

                }

            }

        };

    }



    public ScheduleFile Load()

    {

        try

        {

            using var stream = File.OpenRead(_path);

            return JsonSerializer.Deserialize<ScheduleFile>(stream, _opts) ?? new ScheduleFile();

        }

        catch (Exception ex)

        {

            Console.WriteLine($"Ошибка при загрузке расписания: {ex.Message}");

            return new ScheduleFile();

        }

    }

}