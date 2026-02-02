#include <iostream>
#include <cstdlib>
#include <ctime>

using namespace std;

int main()
{
	srand(time(0));
	int secret = rand() % 100 + 1;
	int guess;
	int tries = 0;


	cout << "===> SIMPLE GUESSING GAME IN C++ <===" << endl;

	do
	{
		cout << "Hello meow!\n" << endl;
		cout << "\nEnter number: ";
		cin >> guess;
		tries++;

		if (guess > secret)
			cout << "Number is too high. Try again!" << endl;
		else if (guess < secret)
			cout << "Number is too low. Try again!" << endl;
		else
			cout << "You made it right, congratulations!" << endl;

		cout << "Attempt: " << tries << endl;

	} while (guess != secret);

	return 0;
}