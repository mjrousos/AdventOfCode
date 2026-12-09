use std::{fs, error::Error};

struct Robot {
    current_waypoint: u8
}

impl Robot {
    fn move_to_waypoint(&mut self, target_waypoint: u8) -> u8 {
        let distance = if target_waypoint > self.current_waypoint {
            target_waypoint - self.current_waypoint
        } else {
            target_waypoint + 6 - self.current_waypoint
        };
        self.current_waypoint = target_waypoint;

        distance
    }
}

fn main() -> Result<(), Box<dyn Error>> {
    let mut instructions = fs::read_to_string("input.txt")?.chars().map(|c| match c {
        'r' => 6,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => panic!("Invalid waypoint character"),
    }).collect::<Vec<u8>>();

    let mut robot = Robot { current_waypoint: 6 };
    let mut total_distance: u32 = 0;

    for target_waypoint in &instructions {
        total_distance += robot.move_to_waypoint(*target_waypoint) as u32;
    }

    println!("Total distance: {}", total_distance);

    instructions.sort_by(|a, b| b.cmp(a));

    let mut robot = Robot { current_waypoint: 6 };
    let mut total_distance: u32 = 0;

    for target_waypoint in &instructions {
        total_distance += robot.move_to_waypoint(*target_waypoint) as u32;
    }

    println!("Total sorted distance: {}", total_distance);

    Ok(())
}