public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.  For 
    /// example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  Assume that length is a positive
    /// integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        // TODO Problem 1 Start
        //recieves 2 numbers, starting number(number), and number of multiples(length)
        //we need to return an array, so we create this:
        double[] results = new double[length];
        //we're using i for the loops, going through each postition
        for (int i = 0; i < length; i++)
        {
            // we're multiplying the starting number and storing them in results
            // since the index is different from the multiplier, we add 1 to each i
            results[i] = number * (i + 1);
        }
        //returning the array
        return results;
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.  For example, if the data is 
    /// List<int>{1, 2, 3, 4, 5, 6, 7, 8, 9} and an amount is 3 then the list after the function runs should be 
    /// List<int>{7, 8, 9, 1, 2, 3, 4, 5, 6}.  The value of amount will be in the range of 1 to data.Count, inclusive.
    ///
    /// Because a list is dynamic, this function will modify the existing data list rather than returning a new list.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // TODO Problem 2 Start
        //we need to figure out how many items move from the end to the beginning
        //create a new list for the new order, cause that's easier than moving them around in the same list
        List<int> rotated = new();
        //data.count says how many items we have, and int i = data.count - amount says on which index we start on
        //i<data.count says when to stop
        //we loop through the end of the list to add the items to a new list
        for (int i = data.Count - amount; i < data.Count; i++)
        {
            rotated.Add(data[i]);
        }
        //we add the leftover items from the beginning of the original
        for (int i = 0; i < data.Count - amount; i++)
        {
            rotated.Add(data[i]);
        }
        //modifying the original list by overriding it with the new one
        data.Clear();
        data.AddRange(rotated);

    }
}
