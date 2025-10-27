namespace trabYoutube.Model
{
    public record class Channel
    {
        private uint _subscribers = 0;
        private uint _videos = 0;

        public Guid Id
        {
            get; set;
        }

        public required string Name
        {
            get; set;
        }

        public List<Video> Videos
        {
            get;
        } = [];

        public void CreateVideo(Video video)
        {
            this.Videos.Add(video);
            _videos++;
        }

        public List<User> Subscribers
        {
            get;
        } = [];

        public void Subscribe(User user)
        {
            this.Subscribers.Add(user);
            _subscribers++;
        }
    }
}