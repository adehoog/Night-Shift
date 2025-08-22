using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TasksCompleted
{
    //0 means not complete, 1 means complete
    //each number corresponds in order to tasks in the task list
    //{TV task, Frames task, Book task, Candle task}
    private static int[] tasks = {0,0,0,0};
    public static int get(int which){
        return tasks[which];
    }
    public static void set(int which){
        tasks[which] = 1;
    }
    public static void reset(){
        tasks[0] = 0;
        tasks[1] = 0;
        tasks[2] = 0;
        tasks[3] = 0;
    }
    public static bool completed(){
        if (tasks[0] == 1 && tasks[1] == 1 && tasks[2] == 1 && tasks[3] == 1)
            return true;
        return false;
    }
}
