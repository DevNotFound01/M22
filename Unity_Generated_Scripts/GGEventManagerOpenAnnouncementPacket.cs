// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGEventManagerOpenAnnouncementPacket : IMessage<GGEventManagerOpenAnnouncementPacket>
    {
        private static readonly MessageParser<GGEventManagerOpenAnnouncementPacket> _parser = new MessageParser<GGEventManagerOpenAnnouncementPacket>(() => new GGEventManagerOpenAnnouncementPacket());
        
        public static MessageParser<GGEventManagerOpenAnnouncementPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGEventManagerOpenAnnouncementPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint tm_stamp_;
        public uint TmStamp
        {
            get { return tm_stamp_; }
            set { tm_stamp_ = value; }
        }

        public GGEventManagerOpenAnnouncementPacket Clone() { return new GGEventManagerOpenAnnouncementPacket(this); }

        public GGEventManagerOpenAnnouncementPacket(GGEventManagerOpenAnnouncementPacket other) : this()
        {
            type_ = other.type_;
            tm_stamp_ = other.tm_stamp_;
        }

        public override bool Equals(object other) { return Equals(other as GGEventManagerOpenAnnouncementPacket); }
        
        public bool Equals(GGEventManagerOpenAnnouncementPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGEventManagerOpenAnnouncementPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
