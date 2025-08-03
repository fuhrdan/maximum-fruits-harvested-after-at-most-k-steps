//*****************************************************************************
//** 2106. Maximum Fruits Harvested After at Most K Steps           leetcode **
//*****************************************************************************

int lowerBound(int* arr, int left, int right, int val)
{
    int res = right + 1;
    while (left <= right)
    {
        int mid = left + (right - left) / 2;
        if (arr[mid] >= val)
        {
            res = mid;
            right = mid - 1;
        }
        else
        {
            left = mid + 1;
        }
    }
    return res;
}

int upperBound(int* arr, int left, int right, int val)
{
    int res = right + 1;
    while (left <= right)
    {
        int mid = left + (right - left) / 2;
        if (arr[mid] > val)
        {
            res = mid;
            right = mid - 1;
        }
        else
        {
            left = mid + 1;
        }
    }
    return res;
}

int maxTotalFruits(int** fruits, int fruitsSize, int* fruitsColSize, int startPos, int k)
{
    int* indices = (int*) malloc(sizeof(int) * fruitsSize);
    int* prefixSum = (int*) malloc(sizeof(int) * (fruitsSize + 1));
    int retval = 0;

    prefixSum[0] = 0;
    for (int i = 0; i < fruitsSize; i++)
    {
        indices[i] = fruits[i][0];
        prefixSum[i + 1] = prefixSum[i] + fruits[i][1];
    }

    for (int x = 0; x <= k / 2; x++)
    {
        int y = k - 2 * x;

        // move left x steps, then right y steps
        int left = startPos - x;
        int right = startPos + y;
        int start = lowerBound(indices, 0, fruitsSize - 1, left);
        int end = upperBound(indices, 0, fruitsSize - 1, right);
        int total = prefixSum[end] - prefixSum[start];
        if (total > retval)
        {
            retval = total;
        }

        // move right x steps, then left y steps
        left = startPos - y;
        right = startPos + x;
        start = lowerBound(indices, 0, fruitsSize - 1, left);
        end = upperBound(indices, 0, fruitsSize - 1, right);
        total = prefixSum[end] - prefixSum[start];
        if (total > retval)
        {
            retval = total;
        }
    }

    free(indices);
    free(prefixSum);
    return retval;
}