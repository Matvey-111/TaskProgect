using AutoMapper;
using TodoService.Models;

namespace TodoService.DTOs
{
    public class TaskProfile : Profile
    {
        public TaskProfile()
        {
            CreateMap<TaskModel, AddTask>();
            CreateMap<AddTask, TaskModel>();

            CreateMap<TaskModel, ReadTask>();
            CreateMap<ReadTask, TaskModel>();
        }
    }
}
