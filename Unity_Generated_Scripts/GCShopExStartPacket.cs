// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCShopExStartPacket : IMessage<GCShopExStartPacket>
    {
        private static readonly MessageParser<GCShopExStartPacket> _parser = new MessageParser<GCShopExStartPacket>(() => new GCShopExStartPacket());
        
        public static MessageParser<GCShopExStartPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCShopExStartPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TShopExTabData> tabs_ = new Google.Protobuf.Collections.RepeatedField<TShopExTabData>();
        public Google.Protobuf.Collections.RepeatedField<TShopExTabData> Tabs { get { return tabs_; } }

        private uint points_;
        public uint Points
        {
            get { return points_; }
            set { points_ = value; }
        }

        private int cur_limit_;
        public int CurLimit
        {
            get { return cur_limit_; }
            set { cur_limit_ = value; }
        }

        private int max_limit_;
        public int MaxLimit
        {
            get { return max_limit_; }
            set { max_limit_ = value; }
        }

        public GCShopExStartPacket Clone() { return new GCShopExStartPacket(this); }

        public GCShopExStartPacket(GCShopExStartPacket other) : this()
        {
            vid_ = other.vid_;
            tabs_.Add(other.tabs_);
            points_ = other.points_;
            cur_limit_ = other.cur_limit_;
            max_limit_ = other.max_limit_;
        }

        public override bool Equals(object other) { return Equals(other as GCShopExStartPacket); }
        
        public bool Equals(GCShopExStartPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCShopExStartPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
