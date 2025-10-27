namespace trabYoutube.Model
{
    public record class User
    {
        public Guid Id
        {
            get; set;
        }

        public required string Name
        {
            get; set;
        }

        //likes video
        public List<Video> LikedVideos
        {
            get;
        } = [];

        public void LikeVideo(Video video)
        {
            this.LikedVideos.Add(video);
            video.Like();
        }

        //dislikes video
        public void DislikeVideo(Video video)
        {
            video.Dislike();
        }

        //view
        public List<Video> ViewedVideos
        {
            get;
        } = [];

        public void ViewVideo(Video video)
        {
            this.ViewedVideos.Add(video);
            video.View();
        }

        //Subscription
        public List<Channel> SubscribedChannels
        {
            get;
        } = [];

        public void Subscribe(Channel channel)
        {
            this.SubscribedChannels.Add(channel);
            channel.Subscribe(this);
        }

        //likes comments
        public void LikeComment(Comment comment)
        {
            comment.Like();
        }

        //dislikes comments
        public void DislikeComment(Comment comment)
        {
            comment.Dislike();
        }


    }
}