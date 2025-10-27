namespace trabYoutube.Model
{
    public record class Video
    {
        private uint _likes = 0;
        private uint _dislikes = 0;
        private uint _views = 0;

        public Guid Id
        {
            get; set;
        }
        
        public required string Title
        {
            get; set;
        }

        public required string Description
        {
            get; set;
        }

        public required uint Runtime
        {
            get; set;
        }

        public required Channel Channel
        {
            get; set;
        }

        //likes
        public uint Likes
        {
            get
            {
                return _likes;
            }
        }

        public void Like()
        {
            _likes++;
        }

        //dislikes
        public uint Dislikes
        {
            get
            {
                return _dislikes;
            }
        }

        public void Dislike()
        {
            _dislikes++;
        }

        //views
        public uint Views
        {
            get
            {
                return _views;
            }
        }

        public void View()
        {
            _views++;
        }

        //comments
        public List<Comment> Comments
        {
            get;
        } = [];
    }
}