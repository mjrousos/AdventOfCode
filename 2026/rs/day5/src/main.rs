use crate::operation::Operation;
use std::{collections::HashSet, fs, io::{Error, ErrorKind}};
use regex::Regex;

mod operation;

const ITERATIONS: usize = 3;

fn main() -> Result<(), Box<dyn std::error::Error>> {
    let re = Regex::new(r"\[(\S*)\]")?;
    let input = fs::read_to_string("input.txt")?;

    let operations = re.captures_iter(&input)
        .map(|c| Operation::parse(&c[1].to_string())
            .ok_or_else(|| Error::new(ErrorKind::InvalidData, format!("Failed to parse operation {}", &c[0]))))
        .collect::<Result<Vec<Operation>, _>>()?;

    let mut visited_numbers: HashSet<i32> = HashSet::new();
    let mut numbers_to_visit: HashSet<i32> = HashSet::from([0]);

    for _ in 0..ITERATIONS {
        visited_numbers.extend(numbers_to_visit.iter().copied());
        let mut next_numbers: HashSet<i32> = HashSet::new();

        for number in numbers_to_visit.drain() {
            for operation in &operations {
                let next_number = operation.apply(number);

                if !visited_numbers.contains(&next_number) {
                    next_numbers.insert(next_number);
                }
            }
        }

        numbers_to_visit = next_numbers;
    }
    visited_numbers.extend(numbers_to_visit.iter().copied());

    println!("{:?}", visited_numbers);
    println!("Sum of visited numbers: {}", visited_numbers.iter().sum::<i32>());

    visited_numbers.clear();
    numbers_to_visit = HashSet::from([0]);

    while !numbers_to_visit.is_empty() {
        visited_numbers.extend(numbers_to_visit.iter().copied());
        let mut next_numbers: HashSet<i32> = HashSet::new();

        for number in numbers_to_visit.drain() {
            for operation in &operations {
                let next_number = operation.apply(number);

                if !visited_numbers.contains(&next_number) && next_number < 10_000 {
                    next_numbers.insert(next_number);
                }
            }
        }

        numbers_to_visit = next_numbers;
    }
    visited_numbers.extend(numbers_to_visit.iter().copied());

    println!("Reachable numbers count: {}", visited_numbers.len());
    println!("Sum of reachable numbers: {}", visited_numbers.iter().sum::<i32>());

    Ok(())
}
