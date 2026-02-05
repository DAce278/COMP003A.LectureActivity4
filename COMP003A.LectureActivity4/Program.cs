namespace COMP003A.LectureActivity4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int taskNumber = 1;

            while (taskNumber <= 5)
            {
                Console.WriteLine($"Task {taskNumber} completed");
                taskNumber++;
            }
            // loop that incrementally lists tasks completed from 1 to 5

            int attempt = 1;
            do
            {
                Console.WriteLine($"Attempt {attempt}");
                attempt++;
            }
            while (attempt <= 3);
            /*  This loop executes multiple times because the condition is checked after the loop body is completed
             *  This loop incrementally lists attempts from 1 to 3
             */

            for (int i = 1; i <= 4; i++)
            {
                Console.WriteLine($"Step {i}");
            }

            // A for loop is appropriate here because for loops are good at incremental changes per loop which is the goal of this loop.

            int number = 1;

            while (number <= 6)
            {
                number++;
                if (number == 4)
                {
                    continue;
                }
                else if (number == 6)
                {
                    break;
                }
                else
                {

                }
                Console.WriteLine(number);

                // Continue will cause the number 4 to be skipped and skips unnecessary steps
                // Break will cause make the logic leave the loop at that point, causing the loop to end 1 loop before the conditions are false



                /*
                 * 1. For loops are the easiest for me to understand. They simply have a condition and have the change per loop right next to the condition.
                 * 2. Do-While loops required the most careful tracing for me because you have to factor in the first iteration everytime.
                 * 3. Comments helped me remember exactly what the loops were doing when looking back at them and made me think about them in the moment.
                 */
                    
               


            }
        }
    }
}
