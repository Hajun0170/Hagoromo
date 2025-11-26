using UnityEngine;

public class Grader
{
    public static float ScoreBonus(float t)
    {
        float value = 0;
        if (t >= 0.9f)
        {
            value = 2;
        }
        else if (t >= 0.8f)
        {
            value = 1.5f;
        }
        else if (t >= 0.7f)
        {
            value = 1.25f;
        }
        else if (t >= 0.5f)
        {
            value = 1;
        }
        else if (t >= 0.3f)
        {
            value = 0.5f;
        }
        return value;
    }

    public static float RewardGrade(float t)
    {
        float value = 0;

        if (t >= 1)
        {
            value = 1;
        }
        else if (t >= 0.8f)
        {
            value = 0.8f;
        }
        else if (t >= 0.6f)
        {
            value = 0.5f;
        }
        return value;
    }
}
