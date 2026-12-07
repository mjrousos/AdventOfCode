use std::{fs, collections::HashMap, error::Error};

fn main() -> Result<(), Box<dyn Error>>  {
    let mut inputs: Vec<i32> = Vec::new();
    let file_contents = fs::read_to_string("input1.txt")?;
    
    for line in file_contents.lines() {
        inputs.push(line.trim().parse()?);
    }
    
    let mut counters = HashMap::new();

    for input in inputs {
        *counters.entry(input).or_insert(0) += 1;
    }

    let mut first = (0, 0);
    let mut second = (0, 0);
    let mut third = (0, 0);
    let mut least = (0, 0);
    let mut second_least = (0, 0);
    let mut third_least = (0, 0);

    for (key, value) in &counters {
        if *value > first.1 {
            (third, second, first) = (second, first, (*key, *value));
        }
        else if *value > second.1 {
            (third, second) = (second, (*key, *value));
        }
        else if *value > third.1 {
            third = (*key, *value);
        }

        if *value < least.1 || least.1 == 0 {
            (third_least, second_least, least) = (second_least, least, (*key, *value));
        }
        else if *value < second_least.1 || second_least.1 == 0 {
            (third_least, second_least) = (second_least, (*key, *value));
        }
        else if *value < third_least.1 || third_least.1 == 0 {
            third_least = (*key, *value);
        }
    }

    println!("Top three most frequent: {:?}, {:?}, {:?}", first, second, third);
    println!("Product: {:?}", first.0 * second.0 * third.0);

    println!("Top three least frequent: {:?}, {:?}, {:?}", least, second_least, third_least);
    println!("Product: {:?}", least.0 * second_least.0 * third_least.0);

    Ok(())
}
