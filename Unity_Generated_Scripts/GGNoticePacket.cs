// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GGNoticePacket : IMessage<GGNoticePacket>
    {
        private static readonly MessageParser<GGNoticePacket> _parser = new MessageParser<GGNoticePacket>(() => new GGNoticePacket());
        
        public static MessageParser<GGNoticePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GGNoticePacket() { OnConstruction(); }

        partial void OnConstruction();

        private Google.Protobuf.ByteString message_;
        public Google.Protobuf.ByteString Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        private bool big_font_;
        public bool BigFont
        {
            get { return big_font_; }
            set { big_font_ = value; }
        }

        private int lang_id_;
        public int LangId
        {
            get { return lang_id_; }
            set { lang_id_ = value; }
        }

        private uint channel_;
        public uint Channel
        {
            get { return channel_; }
            set { channel_ = value; }
        }

        private uint empire_;
        public uint Empire
        {
            get { return empire_; }
            set { empire_ = value; }
        }

        public GGNoticePacket Clone() { return new GGNoticePacket(this); }

        public GGNoticePacket(GGNoticePacket other) : this()
        {
            message_ = other.message_;
            big_font_ = other.big_font_;
            lang_id_ = other.lang_id_;
            channel_ = other.channel_;
            empire_ = other.empire_;
        }

        public override bool Equals(object other) { return Equals(other as GGNoticePacket); }
        
        public bool Equals(GGNoticePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GGNoticePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
