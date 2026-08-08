//task 1
/*int mx = -999;
for(;;)
{
    int a = Convert.ToInt32(Console.ReadLine());
    if (a == 0)
    {
        break;
    }
    mx = Math.Max(mx , a);
}
Console.WriteLine(mx);*/

//task 2
/*int a = Convert.ToInt32(Console.ReadLine());
int n = Convert.ToInt32(Console.ReadLine());
int cnt = 0;
for(int i = a+1; i <= a*n ; i++)
{
    cnt += i;
}
Console.WriteLine(cnt);*/

//Task 3
/* int cnt = 0;
int y=-1;
for(;;)
{
    int a = Convert.ToInt32(Console.ReadLine());
    if (y==0 && a == 0)
    {
        break;
    }
    cnt += a;
    y=a;
}
Console.WriteLine(cnt); */

//task 4
/* int a = Convert.ToInt32(Console.ReadLine());
int [] arr = new int[a];
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a; i++)
{
    if(arr[i] > 0 && arr[i+1] > 0 || arr[i] < 0 && arr[i+1] < 0)
    {
        Console.WriteLine("YES");
        break;
    }
    else
    {
        Console.WriteLine("NO");
        break;
    }
} */

//task 5
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];

for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for (int i = 0; i < a; i++)
{
    int cnt = 0;
    for(int j = 0; j < a; j++)
    {
        if (arr[i] == arr[j])
        {
            cnt++;
        }
    }
    if(cnt > 1)
    {
        Console.WriteLine(arr[i]);
    }
} */

//task 6
/* int a = Convert.ToInt32(Console.ReadLine());
int mn = 999;
int[] arr = new int[a];
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0 ; i < a; i++)
{
    if(arr[i] < mn)
    {
        mn = arr[i];
    }
}
Console.WriteLine(mn); */

//task 7
/* int sum = 0;
int cnt = 0;
for(;;)
{
    Console.WriteLine("Give a number:");
    Console.Write(">");
    int a = Convert.ToInt32(Console.ReadLine());
    if(a == 0)
    {
        break;
    }
    sum += a;
    cnt ++;
}
    Console.WriteLine($"Sum of numbers: {sum}");
    Console.WriteLine($"Count of numbers: {cnt}"); */

//task 8
/* int a = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"{a/100} + {a/10%10} + {a%10} = {(a/100)+(a/10%10)+(a%10)}");
Console.WriteLine($"{a/100} * {a/10%10} * {a%10} = {(a/100)*(a/10%10)*(a%10)}"); */

//task 9
/* int  a = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"{a%10}{a/10%10}{a/100%10}{a/1000%10}{a/10000}"); */

//task 10
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a; i++)
{
    int cnt = 0;
    for(int j = 1; j <= arr[i]; j++){
    if(arr[i] % j == 0)
    {
        cnt++;
    }

    }
if(cnt > 2)
{
    Console.WriteLine(arr[i]);
}
} */

//task 11
/* int a = Convert.ToInt32(Console.ReadLine());
int b = Convert.ToInt32(Console.ReadLine());
int c = Convert.ToInt32(Console.ReadLine());

if(a < 100) a=(a*5)/100 + a;
else if(a <= 200) a=(a*7)/100 + a;
else if(a > 200) a=(a*10)/100 + a;

if(b < 100) b=(b*5)/100 + b;
else if(b <= 200) b=(b*7)/100 + b;
else if(b > 200) b=(b*10)/100 + b;

if(c < 100) c=(c*5)/100 + c;
else if(c <= 200) c=(c*7)/100 + c;
else if(c > 200) c=(c*10)/100 + c;

Console.WriteLine(a);
Console.WriteLine(b);
Console.WriteLine(c); */

//task 12

/* int a = Convert.ToInt32(Console.ReadLine());
int cnt = 1;
int [] arr = new int[a];

for(int i = 0 ; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a-1; i++)
{
    cnt *= arr[i];
    if (arr[i] > 0)
    {
        Console.Write(arr[i] + "*");
    }
    if(arr[i] < 0)
    {
        Console.Write("(" + arr[i] + ")" + "*");
    }
}
Console.WriteLine($"{arr[a-1]}={cnt*arr[a-1]}"); */

//task 13

/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
int mx = -999;
int mxinx = 0;
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a; i++)
{
    if (arr[i] > mx)
    {
        mx = arr[i];
        mxinx = i;
    }
} 
Console.WriteLine(mxinx); */

//task 14

/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
 for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a; i++)
{
    int cnt = 0;
    for(int j = 0 ; j < a; j++)
    {
        if(arr[i] == arr[j])
        {
            cnt ++;
        }
    }
    if(cnt == 1)
    {
        Console.WriteLine(arr[i]);
    }
} */

//task 15
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
int mx = 999;
int mxinx = 0;
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a; i++)
{
    if (arr[i] < mx)
    {
        mx = arr[i];
        mxinx = i;
    }
} 
Console.WriteLine(mxinx); */

//task 16
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
int cnt = 0;
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 1 ; i < a - 1 ; i++)
{
    if (arr[i] > arr[i - 1] && arr[i] > arr[i + 1])
    {
        cnt++;
    }
}
Console.WriteLine(cnt); */

//task 17

/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
int cnt = 0;
int snt = 0;
for(int i = 0; i < a - 1; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a ; i++)
{
    if(arr[i] > 0 && arr[i + 1] > 0 || arr[i] < 0 && arr[i + 1] < 0)
    {
        cnt = arr[i];
        snt = arr[i + 1];
    }
}
Console.WriteLine(cnt);
Console.WriteLine(snt); */

//task 18
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a; i++)
{
    if(arr[i] % 2 != 0)
    {
        Console.Write(i + " ");
    }
} */

//task 19
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
int n = Convert.ToInt32(Console.ReadLine());
int b = Convert.ToInt32(Console.ReadLine());
    for(int j = n; j < b; j++)
    {
        if(arr[j] % 2 != 0)
        {
            Console.Write(arr[j] + " ");
        }
    } */

//task 20
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0 ; i < a; i++)
{
    if(arr[i] % 2 != 0)
    {
        Console.Write(arr[i] * arr[i] + " ");
    }
} */

//stepic 1
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
int cnt = 0;
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a - 1; i++)
{
    if(arr[i] < arr[i + 1])
    {
        cnt++;
    }
}
Console.Write(cnt + " "); */

//stepic 2
 /* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
int cnt = 0;
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a - 1; i++)
{
    if(arr[i] > arr[i + 1])
    {
        cnt++;
    }
}
Console.Write(cnt); */

//stepic 3
/*  int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a - 1; i += 2)
{
    int cnt = arr[i];
    arr[i] = arr[i + 1];
    arr[i + 1] = cnt;
}
for(int i = 0; i < a; i++)
{
    Console.Write(arr[i] + " ");
} */

//stepic 4
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
int cnt = arr[a - 1];
for(int i = a - 1; i > 0 ; i --)
{
    arr[i] = arr[i - 1];
}
arr[0] = cnt;
for(int i = 0; i < a; i++)
{
    Console.Write(arr[i] + " ");
} */

//strepic 5
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
int mx = -999;
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a; i++)
{
    if(arr[i] > mx)
    {
        mx = arr[i];
    }
}
Console.Write(mx); */

//stepic 6
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
int mx = 999;
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a; i++)
{
    if(arr[i] < mx && arr[i] > 0)
    {
        mx = arr[i];
    }
}
Console.Write(mx); */

//stepic 7
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
int mx = 999;
int cnt = 0;
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a; i++)
{
    if(arr[i] < mx && arr[i] % 2 != 0)
    {
        mx = arr[i];
        Console.Write(mx);
        break;
    }
    else
    {
        Console.Write(cnt);
        break;
    }
} */

//stepic 8
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a; i++)
{
    if(arr[i] % 3 == 0 || arr[i] % 5 == 0 || arr[i] % 8 == 0)
    {
        Console.Write(arr[i] + " ");
    }
} */

//stepic 9
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
int cnt = 0;
for(int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0 ; i < a; i++)
{
    if(arr[i] > 0)
    {
        cnt++;
    }
}
Console.Write(cnt); */

//stepic 10
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
int cnt = 0;
for(int i = 0; i < a; i ++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
for(int i = 0 ; i < a; i ++)
{
    if(arr[i] % 3 == 0)
    {
        Console.Write(arr[i] + " ");
        cnt++;
    }
}
if(cnt == 0)
{
    Console.Write("NO");
} */